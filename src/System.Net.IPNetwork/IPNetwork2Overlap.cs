// <copyright file="IPNetwork2overlap.cs" company="IPNetwork">
// Copyright (c) IPNetwork. All rights reserved.
// </copyright>

namespace System.Net;

using System.Numerics;

/// <summary>
/// Overlap.
/// </summary>
public sealed partial class IPNetwork2
{
    /// <summary>
    /// return true is network2 overlap network.
    /// </summary>
    /// <param name="network2">The network to test.</param>
    /// <returns>true if network2 overlaps into the IP Network; otherwise, false.</returns>
    public bool Overlap(IPNetwork2 network2)
    {
        if (network2 == null)
        {
            throw new ArgumentNullException(nameof(network2));
        }

        Snapshot snapshot = this.state;
        Snapshot other = network2.state;
        if (snapshot.Family != other.Family)
        {
            return false;
        }

        BigInteger uintNetwork = snapshot.Network;
        BigInteger uintBroadcast = snapshot.Broadcast;

        BigInteger uintFirst = other.Network;
        BigInteger uintLast = other.Broadcast;

        bool overlap =
            (uintFirst >= uintNetwork && uintFirst <= uintBroadcast)
            || (uintLast >= uintNetwork && uintLast <= uintBroadcast)
            || (uintFirst <= uintNetwork && uintLast >= uintBroadcast)
            || (uintFirst >= uintNetwork && uintLast <= uintBroadcast);

        return overlap;
    }
}