namespace ProjectContainerShip;

public class DrawningContainerShip
{
    /// <summary>
    /// Класс-сущность
    /// </summary>
    public EntityContainerShip? EntityContainerShip { get; private set; }

    /// <summary>
    /// Ширина окна 
    /// </summary>
    private int? _pictureWidth;

    /// <summary>
    /// Высота окна
    /// </summary>
    private int? _pictureHeight;

    /// <summary>
    /// Левая координата прорисовки контейнеровоза
    /// </summary>
    private int? _startPosX;

    /// <summary>
    /// Верхняя координата прорисовки контейнеровоза
    /// </summary>
    private int? _startPosY;

    /// <summary>
    /// Ширина прорисовки контейнеровоза
    /// </summary>
    private readonly int _drawningContainerShipWidth = 120;

    /// <summary>
    /// Высота прорисовки контейнеровоза
    /// </summary>
    private readonly int _drawningContainerShipHeight = 40;

    /// <summary>
    /// Инициализация свойств
    /// </summary>
    /// <param name="speed">Скорость</param>
    /// <param name="weight">Вес</param>
    /// <param name="bodycolor">Основной цвет</param>
    /// <param name="additionalcolor">Дополнительный цвет</param>
    /// <param name="crane">Признак наличия крана</param>
    /// <param name="container">Признак наличия контейнеров</param>
    public void Init(int speed, double weight, Color bodycolor, Color additionalcolor, bool crane, bool container)
    {
        EntityContainerShip = new EntityContainerShip();
        EntityContainerShip.Init(speed,weight,bodycolor,additionalcolor,crane,container);
        _pictureWidth = null;
        _pictureHeight = null;
        _startPosX = null;
        _startPosY = null;
    }

    /// <summary>
	/// Установка границ поля
	/// </summary>
	/// <param name="width">Ширина поля</param>
	/// <param name="height">Высота поля</param>
	/// <returns>true - границы заданы, false - проверка не пройдена, нельзя разместить объект в этих размерах</returns>
	public bool SetPictureSize(int width, int height)
    {
        if (_drawningContainerShipWidth > width || _drawningContainerShipHeight> height)
        {
            return false;
        }

        _pictureWidth = width;
        _pictureHeight = height;
        if (_startPosX.HasValue || _startPosY.HasValue)
        {
            if (_startPosX + _drawningContainerShipWidth > _pictureWidth)
            {
                _startPosX = _pictureWidth - _drawningContainerShipWidth;
            }
            else if (_startPosX < 0) _startPosX = 0;
            if (_startPosY + _drawningContainerShipHeight > _pictureHeight)
            {
                _startPosY = _pictureHeight - _drawningContainerShipHeight;
            }
            else if (_startPosY < 0) _startPosY = 0;
        }
        return true;
    }

    /// <summary>
	/// Установка позиции
	/// </summary>
	/// <param name="x">Координата X</param>
	/// <param name="y">Координата Y</param>
	public void SetPosition(int x, int y)
    {
        if (!_pictureWidth.HasValue || !_pictureHeight.HasValue)
        {
            return;
        }
       
        if (x + _drawningContainerShipWidth > _pictureWidth)
        {
            _startPosX = _pictureWidth - _drawningContainerShipWidth;
        }
        else if (x < 0) _startPosX = 0;
        else _startPosX = x;

        if (y + _drawningContainerShipHeight > _pictureHeight)
        {
            _startPosY = _pictureHeight - _drawningContainerShipHeight;
        }
        else if (y < 0) _startPosY = 0;
        else _startPosY = y;
    }

    /// <summary>
	/// Изменение направления перемещения
	/// </summary>
	/// <param name="direction">Направление</param>
	/// <returns>true - перемещене выполнено, false - перемещение невозможно</returns>
	public bool MoveTransport(DirectionType direction)
    {
        if (EntityContainerShip == null || !_startPosX.HasValue || !_startPosY.HasValue)
        {
            return false;
        }

        switch (direction)
        {
            //влево
            case DirectionType.Left:
                if (_startPosX.Value - EntityContainerShip.Step > 0)
                {
                    _startPosX -= (int)EntityContainerShip.Step;
                }
                return true;
            //вверх
            case DirectionType.Up:
                if (_startPosY.Value - EntityContainerShip.Step > 0)
                {
                    _startPosY -= (int)EntityContainerShip.Step;
                }
                return true;
            // вправо
            case DirectionType.Right:
                if (_startPosX.Value + _drawningContainerShipWidth + EntityContainerShip.Step < _pictureWidth)
                {
                    _startPosX += (int)EntityContainerShip.Step;
                }
                return true;
            //вниз
            case DirectionType.Down:
                if (_startPosY.Value + _drawningContainerShipHeight + EntityContainerShip.Step < _pictureHeight)
                {
                    _startPosY += (int)EntityContainerShip.Step;
                }
                return true;
            default:
                return false;
        }
    }

    /// <summary>
	/// Прорисовка объекта
	/// </summary>
	/// <param name="g"></param>
	public void DrawTransport(Graphics g)
    {
        if (EntityContainerShip == null || !_startPosX.HasValue || !_startPosY.HasValue)
        {
            return;
        }

        Pen pen = new(Color.Black);
        Brush additionalBrush = new SolidBrush(EntityContainerShip.AdditionalColor);

        //Корпус контейнеровоза
        g.DrawPolygon(pen, new Point[]
        {
        new Point((int)_startPosX+10,(int)_startPosY+20),new Point((int)_startPosX+100,(int)_startPosY+20),
        new Point((int) _startPosX + 80,(int) _startPosY + 40),new Point((int)_startPosX+30,(int)_startPosY+40),
        new Point((int)_startPosX+30,(int)_startPosY+40),new Point((int)_startPosX+10,(int)_startPosY+20)
        }
        );


        Brush br = new SolidBrush(EntityContainerShip.BodyColor);
        g.FillPolygon(br, new Point[]
        {
        new Point((int)_startPosX+10,(int)_startPosY+20),new Point((int)_startPosX+100,(int)_startPosY+20),
        new Point((int) _startPosX + 80,(int) _startPosY + 40),new Point((int)_startPosX+30,(int)_startPosY+40),
        new Point((int)_startPosX+30,(int)_startPosY+40),new Point((int)_startPosX+10,(int)_startPosY+20)
        }
        );

        //Метка на корпусе контейнеровоза
        g.DrawLine(pen, (int)_startPosX + 28, (int)_startPosY + 23, (int)_startPosX + 28, (int)_startPosY + 31);
        g.DrawLine(pen, (int)_startPosX + 25, (int)_startPosY + 27, (int)_startPosX + 31, (int)_startPosY + 27);
        g.DrawLine(pen, (int)_startPosX + 26, (int)_startPosY + 31, (int)_startPosX + 30, (int)_startPosY + 31);

        //Длинный контейнер справа
        g.DrawRectangle(pen,(int)_startPosX+40,(int)_startPosY+10,57,10);
        g.FillRectangle(br, (int)_startPosX + 40, (int)_startPosY + 10, 57, 10);

        //Кран
        if (EntityContainerShip.Crane)
        {
            g.DrawLine(pen, (int)_startPosX + 70, (int)_startPosY + 10, (int)_startPosX + 70, (int)_startPosY);
            g.DrawLine(pen, (int)_startPosX + 70, (int)_startPosY, (int)_startPosX + 110, (int)_startPosY);
            g.DrawLine(pen, (int)_startPosX + 70, (int)_startPosY, (int)_startPosX + 110, (int)_startPosY + 5);
            g.DrawLine(pen, (int)_startPosX + 110, (int)_startPosY, (int)_startPosX + 110, (int)_startPosY + 30);

            //Хваталка крана
            g.DrawLine(pen,(int)(_startPosX + 100),(int)(_startPosY + 30), (int)_startPosX + 120, (int)(_startPosY + 30));
            g.DrawLine(pen, (int)(_startPosX + 100), (int)(_startPosY + 30), (int)_startPosX + 100, (int)(_startPosY + 35));
            g.DrawLine(pen, (int)(_startPosX + 120), (int)(_startPosY + 30), (int)_startPosX + 120, (int)(_startPosY + 35));
        }

        //Контейнер
        if (EntityContainerShip.Container)

        {
            // Верхний маленький контейнер
            Point[] container =
                {
                    new Point((int)_startPosX + 30, (int)_startPosY + 10),
                    new Point((int)_startPosX + 30, (int)_startPosY ),
                    new Point((int)_startPosX + 55, (int)_startPosY),
                    new Point((int)_startPosX + 55, (int)_startPosY + 10)
                };

            g.FillPolygon(additionalBrush, container);
            g.DrawPolygon(pen, container);

            //Контейнер под маленьким контейнером
            g.FillRectangle(additionalBrush, (int)_startPosX + 20, (int)_startPosY + 10, 27, 10);
            g.DrawRectangle(pen, (int)_startPosX + 20, (int)_startPosY + 10, 27, 10);
            
        }
    }

}
