using CoreWCF;
using Microsoft.EntityFrameworkCore;
using SmartIndustry.SoapService.Data;
using SmartIndustry.SoapService.Models;

namespace SmartIndustry.SoapService
{
    // Esta classe implementa a interface IInventoryService que criaste antes
    public class InventoryService : IInventoryService
    {
        private readonly SoapDbContext _context;

        // O construtor recebe a ligação à Base de Dados (Injeção de Dependência)
        public InventoryService(SoapDbContext context)
        {
            _context = context;
        }

        // Implementação do método CheckStock
        public async Task<string> CheckStock(string partCode)
        {
            // Vai à tabela InventoryParts procurar pelo código
            var part = await _context.InventoryParts.FindAsync(partCode);

            if (part == null)
                return $"Peça '{partCode}' não encontrada no sistema.";

            return $"Produto: {part.Name} | Stock Atual: {part.StockQuantity} | Preço Unitário: {part.Price}€";
        }

        // Implementação do método UpdateStock
        public async Task<bool> UpdateStock(string partCode, int quantityChange)
        {
            var part = await _context.InventoryParts.FindAsync(partCode);

            if (part == null) return false; // Se não existe, falha

            // Atualiza a quantidade (pode ser positivo para entrada ou negativo para saída)
            part.StockQuantity += quantityChange;

            // Guarda as alterações na Base de Dados
            await _context.SaveChangesAsync();
            return true;
        }
    }
}