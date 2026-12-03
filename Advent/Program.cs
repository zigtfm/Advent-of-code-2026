using System.Diagnostics.CodeAnalysis;
using Advent;


void testDay1()
{
	new Problem(
		day: "1",
		tests: [186276],
		solution: Day1.SolutionA
	).Test();

	new Problem(
		day: "1",
		tests: [193050],
		solution: Day1.SolutionB
	).Test();
}

async Task testDay2()
{
	await new Problem(
		day: "2",
		tests: [16],
		solution: Day2.SolutionA
	).TestAndSolve();

	await new Problem(
		day: "2",
		tests: null,
		solution: Day2.SolutionB
	).Solve();
}

async Task solveDay3()
{
	await new Problem(
		day: "3",
		tests: [2],
		solution: Day3.SolutionA
	).Solve();

	await new Problem(
		day: "3",
		tests: null,
		solution: Day3.SolutionB
	).Solve();

}

await solveDay3();