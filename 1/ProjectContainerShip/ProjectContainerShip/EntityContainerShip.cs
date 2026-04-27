namespace ProjectContainerShip;

    /// <summary>
    /// Класс-сущность Контейнеровоз
    /// </summary>
    public class EntityContainerShip
    {   
        /// <summary>
        /// Скорость
        /// </summary>
        public int Speed { get; private set; }
        
        /// <summary>
        /// Вес
        /// </summary>
        public double Weight { get; private set; }
        
        /// <summary>
        /// Основной цвет
        /// </summary>
        public Color BodyColor { get; private set; }
        
        /// <summary>
        /// Дополнительный цвет (для опциональных элементов)
        /// </summary>
        public Color AdditionalColor { get; private set; }

        /// <summary>
        /// Признак (опция) наличия крана
        /// </summary>
        public bool Crane { get; private set; }

        /// <summary>
        /// Признак (опция) наличия контейнеров
        /// </summary>
        public bool Container { get; private set; }
        
        /// <summary>
        /// Шаг перемещения грузового судна 
        /// </summary>
        public double Step => Speed * 100 / Weight;
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="speed">Скорость</param>
        /// <param name="weight">Вес контейнеровоза</param>
        /// <param name="bodyColor">Основной цвет</param>
        /// <param name="additionalColor">Дополнительный цвет</param>
        /// <param name="crane">Признак наличия крана</param>
        /// <param name="container">Признак наличия контейнеров</param>
        public void Init(int speed, double weight, Color bodyColor, Color additionalColor, bool crane, bool container)
        {
            Speed = speed;
            Weight = weight;
            BodyColor = bodyColor;
            AdditionalColor = additionalColor;
            Crane = crane;
            Container = container;
        }

    }
