namespace Franchise.Domain.Enums
{
    public enum ContractStatus : byte
    {
        Drafted = 1,
        Sent = 2,
        FranchiseeSigned = 3,
        FullySigned = 4,
        Rejected = 5,
        Expired = 6,
        Terminated = 7
    }
}
