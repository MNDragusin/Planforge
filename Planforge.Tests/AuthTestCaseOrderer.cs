using Xunit.Abstractions;
using Xunit.Sdk;

namespace Planforge.Tests;

[AttributeUsage(AttributeTargets.Method)]
public sealed class OrderAttribute(int order) : Attribute
{
    public int Order { get; } = order;
}

public sealed class AuthTestCaseOrderer : ITestCaseOrderer
{
    public IEnumerable<TTestCase> OrderTestCases<TTestCase>(IEnumerable<TTestCase> testCases)
        where TTestCase : ITestCase =>
        testCases.OrderBy(testCase =>
            testCase.TestMethod.Method.GetCustomAttributes(typeof(OrderAttribute))
                .SingleOrDefault()
                ?.GetConstructorArguments()
                .FirstOrDefault() is int order ? order : 0);
}
