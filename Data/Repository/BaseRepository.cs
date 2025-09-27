using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repository;

public abstract class BaseRepository<TEntity, TDomain> : IRepository<TDomain> 
    where TEntity : BaseEntity
    where TDomain : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;
    protected readonly IMapper _mapper;

    protected BaseRepository(
        AppDbContext context,
        IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = _context.Set<TEntity>();
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public virtual async Task<TDomain?> GetByIdAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        return _mapper.Map<TDomain>(entity);// != null ?  _mapper.Map<TDomain>(entity) : null;
    }

    public virtual async Task<IEnumerable<TDomain>> GetAllAsync()
    {
        var entities = await _dbSet
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<IEnumerable<TDomain>>(entities);
    }

    public virtual async Task<TDomain> AddAsync(TDomain domainModel)
    {
        var entity = _mapper.Map<TEntity>(domainModel);
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return _mapper.Map<TDomain>(entity);
    }

    public virtual async Task<TDomain> UpdateAsync(TDomain domainModel)
    {
        var entity = _mapper.Map<TEntity>(domainModel);
        
        // Detach existing tracked entity with same ID
        var existingEntity = await _dbSet.FindAsync(entity.Id);
        if (existingEntity != null)
        {
            _context.Entry(existingEntity).State = EntityState.Detached;
        }
        
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return _mapper.Map<TDomain>(entity);
    }

    public virtual async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null) return false;

        _dbSet.Remove(entity);
        return await _context.SaveChangesAsync() > 0;
    }
    
    public virtual async Task<bool> ExistsAsync(Guid id)
    {
        return await _dbSet.AnyAsync(e => e.Id == id);
    }

    // public virtual async Task<IEnumerable<TDomain>> FindAsync(
    //     Expression<Func<TEntity, bool>> predicate,
    //     params Expression<Func<TEntity, object>>[] includes)
    // {
    //     var query = _dbSet.AsQueryable();
        
    //     foreach (var include in includes)
    //     {
    //         query = query.Include(include);
    //     }

    //     return await query
    //         .Where(predicate)
    //         .AsNoTracking()
    //         .Select(e => _toDomain(e))
    //         .ToListAsync();
    // }

    // public virtual async Task<TDomain?> FirstOrDefaultAsync(
    //     Expression<Func<TEntity, bool>> predicate,
    //     params Expression<Func<TEntity, object>>[] includes)
    // {
    //     var query = _dbSet.AsQueryable();
        
    //     foreach (var include in includes)
    //     {
    //         query = query.Include(include);
    //     }

    //     var entity = await query
    //         .FirstOrDefaultAsync(predicate);
            
    //     return entity != null ? _toDomain(entity) : null;
    // }

    // public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null)
    // {
    //     return predicate != null 
    //         ? await _dbSet.CountAsync(predicate)
    //         : await _dbSet.CountAsync();
    // }

    // public virtual async Task<(IEnumerable<TDomain> Items, int TotalCount)> GetPagedAsync(
    //     int pageNumber,
    //     int pageSize,
    //     Expression<Func<TEntity, bool>>? predicate = null,
    //     Expression<Func<TEntity, object>>? orderBy = null,
    //     bool ascending = true)
    // {
    //     var query = _dbSet.AsQueryable();

    //     if (predicate != null)
    //     {
    //         query = query.Where(predicate);
    //     }

    //     var totalCount = await query.CountAsync();

    //     if (orderBy != null)
    //     {
    //         query = ascending 
    //             ? query.OrderBy(orderBy) 
    //             : query.OrderByDescending(orderBy);
    //     }

    //     var items = await query
    //         .Skip((pageNumber - 1) * pageSize)
    //         .Take(pageSize)
    //         .AsNoTracking()
    //         .Select(e => _toDomain(e))
    //         .ToListAsync();

    //     return (items, totalCount);
    // }
}
