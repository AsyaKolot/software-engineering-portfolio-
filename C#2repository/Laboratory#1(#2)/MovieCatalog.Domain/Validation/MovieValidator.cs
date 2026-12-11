using System;
using Domain.Entities;

namespace Domain.Validation
{
    public static class MovieValidator
    {
        public static bool Validate(Movie movie, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(movie.Title))
            {
                errorMessage = "Назва фільму не може бути порожньою.";
                return false;
            }

            if (movie.Year < 1888 || movie.Year > DateTime.Now.Year + 5)
            {
                errorMessage = $"Некоректний рік випуску: {movie.Year}.";
                return false;
            }

            if (movie.RuntimeMinutes <= 0)
            {
                errorMessage = "Тривалість фільму має бути більше 0 хвилин.";
                return false;
            }

            if (movie.Rating < 0 || movie.Rating > 10)
            {
                errorMessage = "Рейтинг має бути в межах від 0.0 до 10.0.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

    }
}