using Azure.Core;
using Microsoft.EntityFrameworkCore;
using RateLimiting.Api.Data;
using RateLimiting.Api.Entity;

namespace RateLimiting.Api.Services
{
    public class CrudService(AppDbContext context)
    {
        public async Task<bool> Create(Human request,CancellationToken cancellationToken = default)
        {
            if (request is null) return false;
            var entity = new Human { Id = Guid.NewGuid(), Name = request.Name, Description =request.Description };
            context.Humans.Add(entity);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> Delete(Guid Id,CancellationToken cancellationToken = default)
        {
            var findHuman = await context.Humans.FindAsync(Id, cancellationToken);
            if(findHuman == null) return false;
            context.Humans.Remove(findHuman);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<Human?> Get(Guid Id, CancellationToken cancellationToken = default) => await context.Humans.FirstOrDefaultAsync(s => s.Id == Id);
        public async Task<List<Human>> List(CancellationToken cancellationToken) => await context.Humans.ToListAsync(cancellationToken);
        
    }
}
