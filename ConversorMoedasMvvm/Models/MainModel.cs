using System;
using System.Collections.Generic;

namespace ConversosMoedasMVVM.Models
{

    /// Serviço simples e didático para obter taxas de câmbio fixas.
    /// A taxa representa: 1 unidade da moeda = ? BRL.
    /// Ex.: "USD" => 5.60m significa 1 USD = 5,60 BRL.
    public class CurrencyRateService
    {
        // Fictícias e fixas para não depender de internet (didático).
        private readonly Dictionary<string, decimal> _toBRL = new()
        {
            { "BRL", 1.00m },
            { "USD", 5.60m },
            { "EUR", 6.20m }
        };

        public IReadOnlyCollection<string> GetCurrencies() => _toBRL.Keys;

        /// Converte um valor de "from" para "to" via BRL como base.
        /// Fórmula: valorEmBRL = valor * taxaFrom; resultado = valorEmBRL / taxaTo

        public decimal Convert(decimal amount, string from, string to)
        {
            if (!_toBRL.ContainsKey(from) || !_toBRL.ContainsKey(to))
                throw new ArgumentException("Moeda inválida.");

            decimal fromToBRL = _toBRL[from];
            decimal toToBRL = _toBRL[to];

            decimal emBRL = amount * fromToBRL;
            decimal result = emBRL / toToBRL;

            return Math.Round(result, 6);
        }
    }
}

