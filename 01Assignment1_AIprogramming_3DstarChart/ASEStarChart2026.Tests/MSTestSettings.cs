using Microsoft.VisualStudio.TestTools.UnitTesting;

// Run test methods in parallel. The tests use separate temporary files, so they
// do not share mutable state with each other.
[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
