using System;
using AWE.Domain.Entities;

namespace AWE.BLL.Validators
{
    public static class ProductValidator
    {
        /// <summary>
        /// Validates a Product object. Throws ArgumentException/ArgumentNullException on invalid data.
        /// Method name Validate(product) matches what services call.
        /// </summary>
        public static void Validate(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            if (string.IsNullOrWhiteSpace(product.Name)) throw new ArgumentException("Product name is required.", nameof(product.Name));
            if (product.Price < 0) throw new ArgumentException("Product price cannot be negative.", nameof(product.Price));
            if (product.Stock < 0) throw new ArgumentException("Product stock cannot be negative.", nameof(product.Stock));
        }
    }
}
