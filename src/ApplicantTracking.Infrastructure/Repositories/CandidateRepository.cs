using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using ApplicantTracking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApplicantTracking.Infrastructure.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CandidateRepository> _logger;

        public CandidateRepository(AppDbContext context, ILogger<CandidateRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Candidate>> GetAsync()
        {
            try
            {
                return await _context.Candidates.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar candidatos");
                throw new ApplicationException("Erro ao buscar todos os candidatos");
            }
        }

        public async Task<Candidate> GetByIdAsync(int idCandidate)
        {
            try
            {
                var candidate = await _context.Candidates.FindAsync(idCandidate);

                if (candidate is null)
                {
                    _logger.LogWarning($"Candidato {idCandidate} não encontrado");
                    throw new KeyNotFoundException("Candidato não encontrado");
                }

                return candidate;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar candidato {idCandidate}.");
                throw new ApplicationException("Ocorreu um erro ao buscar o candidato.", ex);
            }
        }

        public async Task AddAsync(Candidate candidate)
        {
            try
            {
                _context.Candidates.Add(candidate);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao adicionar candidato.");
                throw new ApplicationException("Ocorreu um erro ao adicionar o candidato.", ex);
            }

        }
        public async Task UpdateAsync(Candidate candidate)
        {
            try
            {
                _context.Candidates.Update(candidate);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar candidato com ID {candidate.IdCandidate}.");
                throw new ApplicationException("Ocorreu um erro ao atualizar o candidato.", ex);
            }

        }
        public async Task DeleteAsync(int idCandidate)
        {
            try
            {
                var candidate = await _context.Candidates.FindAsync(idCandidate);
                if (candidate == null)
                {
                    _logger.LogWarning("Tentativa de deletar candidato com ID {Id}, mas ele não foi encontrado.", idCandidate);
                    throw new KeyNotFoundException("Candidato não encontrado.");
                }

                _context.Candidates.Remove(candidate);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar candidato com ID {Id}.", idCandidate);
                throw new ApplicationException("Ocorreu um erro ao deletar o candidato.", ex);
            }
        }
    }
}
