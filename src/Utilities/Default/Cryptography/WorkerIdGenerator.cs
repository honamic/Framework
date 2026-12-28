using System.Net.NetworkInformation;

namespace Honamic.Framework.Utilities.Cryptography;

public static class WorkerIdGenerator
{
    /// <summary>
    /// auto generate workerId, try using mac first, if failed, then randomly generate one
    /// </summary>
    /// <param name="maxWorkerId">the highest workerId that may be returned (inclusive)</param>
    /// <returns>workerId, from 0 to maxWorkerId</returns>
    public static int GenerateWorkerId(int maxWorkerId = 1023)
    {
        try
        {
            return GenerateWorkerIdBaseOnMac(maxWorkerId);
        }
        catch
        {
            return GenerateRandomWorkerId(maxWorkerId);
        }
    }

    /// <summary>
    /// use the lowest bits of an available MAC as workerId (10 bits for the default maximum)
    /// </summary>
    /// <returns>workerId</returns>
    private static int GenerateWorkerIdBaseOnMac(int maxWorkerId)
    {
        NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
        //exclude virtual, Loopback and those without a MAC (VPN and tunnel adapters)
        var mac = nics.Where(x =>
                !x.Description.Contains("Virtual") && x.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                x.OperationalStatus == OperationalStatus.Up)
            .OrderByDescending(x => x.Speed)
            .Select(x => x.GetPhysicalAddress().GetAddressBytes())
            .FirstOrDefault(x => x.Length >= 6 && x.Any(b => b != 0));
        if (mac == null) throw new Exception("no available mac found");

        return (int)((mac[4] << 8 | mac[5]) % (maxWorkerId + 1L));
    }

    /// <summary>
    /// randomly generate one as workerId
    /// </summary>
    /// <returns></returns>
    private static int GenerateRandomWorkerId(int maxWorkerId)
    {
        return (int)Random.Shared.NextInt64(maxWorkerId + 1L);
    }
}
