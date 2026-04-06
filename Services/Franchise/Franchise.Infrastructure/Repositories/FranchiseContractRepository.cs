using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Franchise.Infrastructure.Repositories
{
    public class FranchiseContractRepository : IFranchiseContractRepository
    {
        private readonly FranchiseDbContext _context;

        public FranchiseContractRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task CreateContractAsync(FranchiseContract contract)
        {
            await _context.FranchiseContracts.AddAsync(contract);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasActiveContractAsync(Guid franchiseeId)
        {
            return await _context.FranchiseContracts
                .AnyAsync(x => x.FranchiseeId == franchiseeId && x.Status == ContractStatus.FullySigned);
        }

        public async Task<int> GetNextSequenceAsync(int year)
        {
            var prefix = $"FC-{year}-";
            var lastCode = await _context.FranchiseContracts
                .Where(x => x.Code.StartsWith(prefix))
                .OrderByDescending(x => x.Code)
                .Select(x => x.Code)
                .FirstOrDefaultAsync();

            if (lastCode == null) return 1;

            var seqStr = lastCode.Substring(prefix.Length);
            return int.TryParse(seqStr, out var seq) ? seq + 1 : 1;
        }

        public async Task<FranchiseContract?> GetContractByIdAsync(Guid id)
        {
            return await _context.FranchiseContracts
                .Include(x => x.Franchisee)
                .Include(x => x.PackageSelection)
                    .ThenInclude(x => x.Package)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<FranchiseContract>> GetContractsAsync()
        {
            return await _context.FranchiseContracts
                .AsNoTracking()
                .Include(x => x.Franchisee)
                .Include(x => x.PackageSelection)
                    .ThenInclude(x => x.Package)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<FranchiseContract>> GetContractsByFranchiseeIdAsync(Guid franchiseeId)
        {
            return await _context.FranchiseContracts
                .AsNoTracking()
                .Include(x => x.PackageSelection)
                    .ThenInclude(x => x.Package)
                .Where(x => x.FranchiseeId == franchiseeId)
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();
        }

        public async Task<FranchiseContract?> GetActiveContractByFranchiseeIdAsync(Guid franchiseeId, DateTime atUtc)
        {
            return await _context.FranchiseContracts
                .AsNoTracking()
                .Where(x =>
                    x.FranchiseeId == franchiseeId &&
                    x.Status == ContractStatus.FullySigned &&
                    x.StartDate <= atUtc &&
                    x.EndDate >= atUtc)
                .OrderByDescending(x => x.StartDate)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateContractSignedByFranchiseeAsync(Guid id)
        {
            var contract = await _context.FranchiseContracts.FindAsync(id);
            if (contract == null) return false;
            if (string.IsNullOrEmpty(contract.SignedContractFileUrl)) return false;

            contract.FranchiseeSignedAt = DateTime.UtcNow;
            contract.FranchiseeSignatureData = contract.SignedContractFileUrl;
            contract.Status = ContractStatus.FranchiseeSigned;
            contract.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> ExpireSentContractsAsync(DateTime utcNow)
        {
            var contracts = await _context.FranchiseContracts
                .Where(x =>
                    x.Status == ContractStatus.Sent &&
                    !x.SigningTokenUsedAt.HasValue &&
                    x.SigningTokenExpiresAt.HasValue &&
                    x.SigningTokenExpiresAt <= utcNow)
                .ToListAsync();

            foreach (var contract in contracts)
            {
                contract.Status = ContractStatus.Expired;
                contract.UpdatedAt = utcNow;
            }

            if (contracts.Count > 0)
                await _context.SaveChangesAsync();

            return contracts.Count;
        }

        public async Task UpdateContractStatusAsync(Guid id, ContractStatus status, string? rejectReason = null)
        {
            var contract = await _context.FranchiseContracts.FindAsync(id);
            if (contract != null)
            {
                contract.Status = status;
                contract.RejectReason = rejectReason;
                contract.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateContractAsync(FranchiseContract contract)
        {
            contract.UpdatedAt = DateTime.UtcNow;
            _context.FranchiseContracts.Update(contract);
            await _context.SaveChangesAsync();
        }
    }
}
