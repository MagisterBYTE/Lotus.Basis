using BenchmarkDotNet.Running;

using Lotus.Maths.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
