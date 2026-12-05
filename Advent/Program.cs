using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Advent;


bool perf = false;


Problem problemB = new Problem(
	day: "5",
	tests: null,
	solution: Day5.SolutionBEasy
);

await problemB.Solve();



if (perf) {
	MyBenchmarks.Program.Main([]);
}

namespace MyBenchmarks
{
	public class ProblemDay5
	{
		Problem problemA = new Problem(
			day: "5",
			tests: null,
			solution: Day5.SolutionA
		);

		Problem problemB = new Problem(
			day: "5",
			tests: null,
			solution: Day5.SolutionB
		);

		Problem problemBEasy = new Problem(
			day: "5",
			tests: null,
			solution: Day5.SolutionBEasy
		);

		[Benchmark]
		public async Task SolveA()
		{
			await problemA.Solve();
		}

		[Benchmark]
		public async Task SolveB()
		{
			await problemB.Solve();
		}

		[Benchmark]
		public async Task SolveBEasy()
		{
			await problemBEasy.Solve();
		}
	}

	public class Program
	{
		public static void Main(string[] args)
		{
			BenchmarkRunner.Run<ProblemDay5>();
		}
	}
}
