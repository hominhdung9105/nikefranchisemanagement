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
        public async Task<FranchiseContract?> GetByIdAsync(Guid id)
        {
            return await _context.FranchiseContracts
                .Include(c => c.Franchisee)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateContractAsync(FranchiseContract contract)
        {
            contract.UpdatedAt = DateTime.UtcNow;
            _context.FranchiseContracts.Update(contract);
            await _context.SaveChangesAsync();
        }
    }
}
