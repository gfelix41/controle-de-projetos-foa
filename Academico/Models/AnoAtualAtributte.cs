using System;
using System.ComponentModel.DataAnnotations;

namespace academico.Validations
{
    public class AnoAtualAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is int ano && ano == DateTime.Now.Year)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult($"O ano deve ser obrigatoriamente o ano atual ({DateTime.Now.Year}).");
        }
    }
}