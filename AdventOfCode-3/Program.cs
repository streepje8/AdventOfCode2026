using AdventOfCodeShared;

async Task<int> SolvePuzzleOne(string[] input)
{
	var width = input[0].Length;
	var height = input.Length;
	var finalCount = 0;
	var threads = new List<Task>();
	for (var x = 0; x < width; x++)
	{
		for (var y = 0; y < height; y++)
		{
			var pixelX = x;
			var pixelY = y;
			threads.Add(Task.Run(() =>
			{
				var leftTopCorner = input[pixelY][pixelX];
				if(leftTopCorner != '#') return;
				for (var size = 1; size < width - pixelX && size < height - pixelY; size++)
				{
					var rightBottomCorner = input[pixelY + size][pixelX + size];
					if(rightBottomCorner != '#') continue;
					
					var leftBottomCorner = input[pixelY + size][pixelX];
					if(leftBottomCorner != '#') continue;
					
					var topRightCorner = input[pixelY][pixelX + size];
					if(topRightCorner != '#') continue;
					
					Interlocked.Increment(ref finalCount);
				}
			}));
		}
	}
	
	await Task.WhenAll(threads);
	return finalCount;
}

async Task<int> SolvePuzzleTwo(string[] input)
{
	var width = input[0].Length;
	var height = input.Length;
	var finalCount = 0;
	var threads = new List<Task>();
	for (var x = 0; x < width; x++)
	{
		for (var y = 0; y < height; y++)
		{
			var pixelX = x;
			var pixelY = y;
			threads.Add(Task.Run(() =>
			{	
				var leftTopCorner = input[pixelY][pixelX];
				if(leftTopCorner != '#') return;

				for (var yOffset = 0; yOffset < height - pixelY; yOffset++)
				{
					for (var xOffset = 1; xOffset < width - pixelX; xOffset++)
					{
						var rightTopCornerX = pixelX + xOffset;
						var rightTopCornerY = pixelY + yOffset;
						var rightTopCorner = input[rightTopCornerY][rightTopCornerX];
						if(rightTopCorner != '#') continue;

						var leftBottomCornerX = pixelX - yOffset;
						if(leftBottomCornerX < 0) continue;
						var leftBottomCornerY = pixelY + xOffset;
						if(leftBottomCornerY >= height) continue;
						
						var leftBottomCorner = input[leftBottomCornerY][leftBottomCornerX];
						if(leftBottomCorner != '#') continue;

						var rightBottomCornerX = leftBottomCornerX + xOffset;
						if(rightBottomCornerX >= width) continue;
						var rightBottomCornerY = leftBottomCornerY + yOffset;
						if(rightBottomCornerY >= height) continue;
						var rightBottomCorner = input[rightBottomCornerY][rightBottomCornerX];
						if(rightBottomCorner != '#') continue;

						Interlocked.Increment(ref finalCount);
					}
				}
			}));
		}
	}
	
	await Task.WhenAll(threads);
	return finalCount;
}

var inputFile = await AdventOfCode.GetInputLinesAsync();
AdventOfCode.FirstSolution(await SolvePuzzleOne(inputFile));
AdventOfCode.SecondSolution(await SolvePuzzleTwo(inputFile));