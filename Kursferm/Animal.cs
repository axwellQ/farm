using System; // Добавьте эту строку в начало файла

namespace Kursferm
{
    public class Animal
    {
        public int ChipId { get; set; }
        public string AnimalType { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Breed { get; set; }
        public string Color { get; set; }
        public string HealthStatus { get; set; }
        public DateTime DateChipped { get; set; }
        public string Notes { get; set; }
        public bool IsTreated { get; set; } // Новое свойство для отображения статуса лечения
    }
}