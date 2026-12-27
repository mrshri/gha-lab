namespace GhaLab.Tests;

public class UnitTest1
{
   [Fact]
public void Test1()
{
    Assert.Equal(4, 2 + 2);
}
[Fact]
public void RunsOnLinux() => Assert.True(OperatingSystem.IsLinux());
}
