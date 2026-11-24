// <copyright file="IPNetworkOverlapTests.cs" company="IPNetwork">
// Copyright (c) IPNetwork. All rights reserved.
// </copyright>

namespace TestProject.IPNetworkTest;

/// <summary>
/// Test overlap.
/// </summary>
[TestClass]
public class IPNetworkOverlapTests
{
    /// <summary>
    /// Test.
    /// </summary>
    [TestMethod]
    public void TestOverlap2()
    {
        var network1 = IPNetwork2.Parse("10.0.0.0/0");
        IPNetwork2? network2 = null;
        Assert.ThrowsExactly<ArgumentNullException>(() =>
        {
            network1.Overlap(network2!);
        });
    }

    /// <summary>
    ///     Tests Overlap functionality with Overlap3.
    /// </summary>
    [TestMethod]
    public void TestOverlap3()
    {
        var network1 = IPNetwork2.Parse("10.0.0.0/0");
        var network2 = IPNetwork2.Parse("10.0.0.0/0");
        bool result = network1.Overlap(network2);

        Assert.IsTrue(result, "overlap");
    }

    /// <summary>
    ///     Tests Overlap functionality with Overlap4.
    /// </summary>
    [TestMethod]
    public void TestOverlap4()
    {
        var network1 = IPNetwork2.Parse("10.10.0.0/16");
        var network2 = IPNetwork2.Parse("10.10.1.0/24");
        bool result = network1.Overlap(network2);

        Assert.IsTrue(result, "overlap");
    }

    /// <summary>
    ///     Tests Overlap functionality with Overlap5.
    /// </summary>
    [TestMethod]
    public void TestOverlap5()
    {
        var network1 = IPNetwork2.Parse("10.10.0.0/24");
        var network2 = IPNetwork2.Parse("10.10.1.0/24");
        bool result = network1.Overlap(network2);

        Assert.IsFalse(result, "overlap");
    }

    /// <summary>
    ///     Tests Overlap functionality with Overlap6.
    /// </summary>
    [TestMethod]
    public void TestOverlap6()
    {
        var network1 = IPNetwork2.Parse("10.10.1.0/24");
        var network2 = IPNetwork2.Parse("10.10.0.0/16");
        bool result = network1.Overlap(network2);

        Assert.IsTrue(result, "overlap");
    }

    /// <summary>
    ///     Tests that networks of different address families do not overlap nor contain each other.
    /// </summary>
    /// <param name="ipv4">IPv4 network.</param>
    /// <param name="ipv6">IPv6 network.</param>
    [TestMethod]
    [DataRow("0.0.0.0/0", "::1/128")]
    [DataRow("10.0.0.0/8", "::10.0.0.0/120")]
    [DataRow("10.0.0.1/32", "::/0")]
    [DataRow("10.0.0.1/32", "::/64")]
    public void TestOverlapAddressFamily(string ipv4, string ipv6)
    {
        var network4 = IPNetwork2.Parse(ipv4);
        var network6 = IPNetwork2.Parse(ipv6);

        Assert.IsFalse(network4.Overlap(network6), "overlap 4 6");
        Assert.IsFalse(network6.Overlap(network4), "overlap 6 4");
        Assert.IsFalse(network4.Contains(network6), "contains 4 6");
        Assert.IsFalse(network6.Contains(network4), "contains 6 4");
        Assert.IsFalse(network4.TrySupernet(network6, out _), "supernet");
        Assert.AreEqual(network4, network4.Subtract(network6).Single(), "subtract");
    }
}
