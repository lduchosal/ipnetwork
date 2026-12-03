// <copyright file="IPNetworkWideSubnetTests.cs" company="IPNetwork">
// Copyright (c) IPNetwork. All rights reserved.
// </copyright>

namespace TestProject.IPNetworkTest;

/// <summary>
///     Tests for the WideSubnet method in IPNetwork2.
/// </summary>
[TestClass]
public class IPNetworkWideSubnetTests
{
    /// <summary>
    ///     Tests WideSubnet with a diverse set of addresses, expecting a /0 network.
    /// </summary>
    [TestMethod]
    public void WideSubnet1()
    {
        string[] ips = ["1.1.1.1", "255.255.255.255", "2.2.2.2", "0.0.0.0"];
        var ipns = new List<IPNetwork2>();
        foreach (string ip in ips)
        {
            if (IPNetwork2.TryParse(ip, 32, out IPNetwork2? ipn))
            {
                ipns.Add(ipn);
            }
        }

        var ipnetwork = IPNetwork2.WideSubnet(ipns.ToArray());
        Assert.AreEqual("0.0.0.0/0", ipnetwork.ToString(), "ipnetwork");
    }

    /// <summary>
    ///     Tests WideSubnet with addresses in same range, expecting a /4 network.
    /// </summary>
    [TestMethod]
    public void WideSubnet2()
    {
        string[] ips = ["1.1.1.1", "10.0.0.0", "2.2.2.2", "0.0.0.0"];
        var ipns = new List<IPNetwork2>();
        foreach (string ip in ips)
        {
            if (IPNetwork2.TryParse(ip, 32, out IPNetwork2? ipn))
            {
                ipns.Add(ipn);
            }
        }

        var ipnetwork = IPNetwork2.WideSubnet(ipns.ToArray());
        Assert.AreEqual("0.0.0.0/4", ipnetwork.ToString(), "ipnetwork");
    }

    /// <summary>
    /// Tests WideSubnet with addresses in same range
    /// </summary>
    [TestMethod]
    public void WideSubnet3()
    {
        string[] ips = ["192.168.1.45", "192.168.1.65"];
        var ipns = new List<IPNetwork2>();
        foreach (string ip in ips)
        {
            if (IPNetwork2.TryParse(ip, 32, out IPNetwork2? ipn))
            {
                ipns.Add(ipn);
            }
        }

        var ipnetwork = IPNetwork2.WideSubnet(ipns.ToArray());
        Assert.AreEqual("192.168.1.0/25", ipnetwork.ToString(), "ipnetwork");
    }

    /// <summary>
    ///     Tests that WideSubnet contains all the networks, also when one of them contains the others.
    /// </summary>
    /// <param name="networks">Networks to widen.</param>
    /// <param name="expected">Expected network.</param>
    [TestMethod]
    [DataRow("10.0.0.0/24, 10.0.0.0/8, 10.1.0.0/24", "10.0.0.0/8")]
    [DataRow("10.0.0.0/8, 10.0.0.0/24", "10.0.0.0/8")]
    [DataRow("10.0.0.0/30, 10.0.0.4/30", "10.0.0.0/29")]
    [DataRow("2001:db8::/64, 2001:db8::/32, 2001:db8:1::/64", "2001:db8::/32")]
    public void WideSubnetNested(string networks, string expected)
    {
        IPNetwork2[] ipns = networks.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries).Select(IPNetwork2.Parse).ToArray();

        var ipnetwork = IPNetwork2.WideSubnet(ipns);
        Assert.AreEqual(expected, ipnetwork.ToString(), "ipnetwork");
    }

    /// <summary>
    ///     Tests that WideSubnet skips null networks, wherever they are.
    /// </summary>
    [TestMethod]
    public void WideSubnetSkipsNull()
    {
        IPNetwork2[] ipns = [null!, IPNetwork2.Parse("10.0.0.0/24"), null!, IPNetwork2.Parse("10.0.1.0/24")];

        var ipnetwork = IPNetwork2.WideSubnet(ipns);
        Assert.AreEqual("10.0.0.0/23", ipnetwork.ToString(), "ipnetwork");
    }

    /// <summary>
    ///     Tests WideSubnet with a start and an end address.
    /// </summary>
    /// <param name="start">Start address.</param>
    /// <param name="end">End address.</param>
    /// <param name="expected">Expected network.</param>
    [TestMethod]
    [DataRow("192.168.1.45", "192.168.1.65", "192.168.1.0/25")]
    [DataRow("192.168.1.45", "192.168.1.45", "192.168.1.45/32")]
    [DataRow("2001:db8::1", "2001:db8::2", "2001:db8::/126")]
    [DataRow("2001:db8::1", "2001:db8::1", "2001:db8::1/128")]
    [DataRow("::", "ffff::", "::/0")]
    public void WideSubnetStartEnd(string start, string end, string expected)
    {
        var ipnetwork = IPNetwork2.WideSubnet(start, end);
        Assert.AreEqual(expected, ipnetwork.ToString(), "ipnetwork");
    }

    /// <summary>
    ///     Tests WideSubnet with null input to ensure it throws ArgumentNullException.
    /// </summary>
    [TestMethod]
    public void WideSubnetNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
        {
            IPNetwork2.WideSubnet(null!);
        });
    }

    /// <summary>
    ///     Tests WideSubnet with invalid IP addresses to ensure it throws ArgumentException.
    /// </summary>
    [TestMethod]
    public void WideSubnetNull2()
    {
        string[] ips = ["a", "b", "e", "d"];
        var ipns = new List<IPNetwork2>();
        foreach (string ip in ips)
        {
            if (IPNetwork2.TryParse(ip, 32, out IPNetwork2? ipn))
            {
                ipns.Add(ipn);
            }
        }

        Assert.ThrowsExactly<ArgumentException>(() =>
        {
            IPNetwork2.WideSubnet(ipns.ToArray());
        });
    }

    /// <summary>
    ///     Tests WideSubnet with mixed IPv4 and IPv6 addresses to ensure it throws ArgumentException.
    /// </summary>
    [TestMethod]
    public void WideSubnetMixed()
    {
        var ipns = new List<IPNetwork2>
        {
            IPNetwork2.IANA_ABLK_RESERVED1,
            IPNetwork2.Parse("2001:0db8::/64"),
        };
        Assert.ThrowsExactly<ArgumentException>(() =>
        {
            IPNetwork2.WideSubnet(ipns.ToArray());
        });
    }
}
