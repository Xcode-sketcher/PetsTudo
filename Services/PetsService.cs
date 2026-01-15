using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.DTOs;
using PetsTudo.Models;
using PetsTudo.Repositories;

namespace PetsTudo.Services
{
    public class PetsService : IPetsService
    {
        private readonly IPetsRepository _petsRepository;
        public PetsService(IPetsRepository petsRepository)
        {
            _petsRepository = petsRepository;
        }
        public async Task AddPetAsync(PetsCreateRequest pet)
        {
            var novoPet = new Pets
            {
                nome = pet.nome,
                descricao = pet.descricao,
                idade = pet.idade,
                peso = pet.peso,
                fotoUrl = pet.fotoUrl ?? "",
                raca = pet.raca,
                tipo = pet.tipo,
                dataCriacao = DateTime.UtcNow,
            };
            await _petsRepository.AddPetAsync(novoPet);
        }
        public Task DeletePetAsync(int id) =>
            _petsRepository.DeletePetAsync(id);

        public Task<Pets?> GetPetByIdAsync(int id) =>
            _petsRepository.GetPetByIdAsync(id);

        public Task<IEnumerable<Pets>> GetPetsAsync() =>
            _petsRepository.GetAllPetsAsync();

        public async Task UpdatePetAsync(int id, PetsPutRequest request)
        {
            var pet = await _petsRepository.GetPetByIdAsync(id);
            if (pet == null)
            {
                throw new KeyNotFoundException("Pet não encontrado");
            }

            if (request.nome != null) pet.nome = request.nome;
            if (request.raca != null) pet.raca = request.raca;
            if (request.tipo != null) pet.tipo = request.tipo;
            if (request.idade.HasValue) pet.idade = request.idade.Value;
            if (request.peso.HasValue) pet.peso = request.peso.Value;
            if (request.descricao != null) pet.descricao = request.descricao;
            if (request.fotoUrl != null) pet.fotoUrl = request.fotoUrl;

            pet.dataAtualizacao = DateTime.UtcNow;

            await _petsRepository.UpdatePetAsync(pet);
        }
    }
}