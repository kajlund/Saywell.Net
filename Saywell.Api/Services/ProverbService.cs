using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

using Saywell.Api.Data;
using Saywell.Api.Dtos;
using Saywell.Api.Entities;

namespace Saywell.Api.Services;

public class ProverbService
{
  private static readonly Expression<Func<Proverb, ProverbResponse>>
  ToResponseExpression = p => new ProverbResponse(
    p.Id,
    p.Title,
    p.Content,
    p.Author,
    p.Category);

  private static readonly Func<Proverb, ProverbResponse>
    ToResponse = ToResponseExpression.Compile();

  private readonly SaywellDbContext _dbContext;

  // Static constructors execute automatically once per type, before the first instance is created or any static members are referenced.
  public ProverbService(SaywellDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public async Task<IReadOnlyList<ProverbResponse>> GetAllAsync(
    CancellationToken cancellationToken)
  {
    return await _dbContext.Proverbs
      .AsNoTracking()
      .Select(ToResponseExpression)
      .ToListAsync(cancellationToken);
  }

  public async Task<ProverbResponse?> GetByIdAsync(
    Guid id, CancellationToken cancellationToken)
  {
    return await _dbContext.Proverbs
      .AsNoTracking()
      .Where(p => p.Id == id)
      .Select(ToResponseExpression)
      .SingleOrDefaultAsync(cancellationToken);
  }

  public async Task<ProverbResponse> CreateAsync(
    CreateProverbRequest request, CancellationToken cancellationToken)
  {
    var proverb = new Proverb
    {
      Id = Guid.CreateVersion7(),
      Title = request.Title.Trim(),
      Content = request.Content.Trim(),
      Author = request.Author.Trim(),
      Category = request.Category.Trim()
    };
    // Log the state of the entity before adding it to the DbContext
    Console.WriteLine(_dbContext.Entry(proverb).State);
    _dbContext.Proverbs.Add(proverb);

    Console.WriteLine(_dbContext.Entry(proverb).State);
    await _dbContext.SaveChangesAsync(cancellationToken);

    Console.WriteLine(_dbContext.Entry(proverb).State);
    return ToResponse(proverb);
  }

  public async Task<ProverbResponse?> UpdateAsync(
    Guid id,
    UpdateProverbRequest request,
    CancellationToken cancellationToken)
  {
    var proverb = await _dbContext.Proverbs.FindAsync(
      new object[] { id },
      cancellationToken);

    if (proverb is null)
    {
      return null;
    }

    proverb.Title = request.Title.Trim();
    proverb.Content = request.Content.Trim();
    proverb.Author = request.Author.Trim();
    proverb.Category = request.Category.Trim();

    await _dbContext.SaveChangesAsync(cancellationToken);

    return ToResponse(proverb);
  }

  public async Task<bool> DeleteAsync(
    Guid id,
    CancellationToken cancellationToken)
  {
    var proverb = await _dbContext.Proverbs.FindAsync(
      new object[] { id },
      cancellationToken);

    if (proverb is null)
    {
      return false;
    }

    _dbContext.Proverbs.Remove(proverb);

    await _dbContext.SaveChangesAsync(cancellationToken);

    return true;
  }

  public async Task<ProverbResponse?> GetRandomAsync(
  string? category,
  CancellationToken cancellationToken)
  {
    var query = _dbContext.Proverbs
      .AsNoTracking();

    if (category is not null)
    {
      query = query.Where(p =>
        p.Category.ToLower() == category.ToLower());
    }

    return await query
      .OrderBy(p => EF.Functions.Random())
      .Select(ToResponseExpression)
      .FirstOrDefaultAsync(cancellationToken);
  }
}