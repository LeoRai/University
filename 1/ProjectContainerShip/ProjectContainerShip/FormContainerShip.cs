using System;

namespace ProjectContainerShip;

/// <summary>
/// Форма работы с объектом "Контейнеровоз"
/// </summary>
public partial class FormContainerShip : Form
{
    /// <summary>
    /// Поле-объект для прорисовки объекта
    /// </summary>
    private DrawningContainerShip? _drawningContainerShip;

    /// <summary>
    /// Конструктор формы
    /// </summary>
    public FormContainerShip()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Метод прорисовки контейнеровоза
    /// </summary>
    private void Draw()
    {
        if (_drawningContainerShip == null)
        {
            return;
        }

        Bitmap bmp = new(pictureBoxContainerShip.Width, pictureBoxContainerShip.Height);
        Graphics gr = Graphics.FromImage(bmp);
        _drawningContainerShip.DrawTransport(gr);
        pictureBoxContainerShip.Image = bmp;
    }

    /// <summary>
    /// Обработка нажатия кнопки "Создать"
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ButtonCreateContainerShip_Click(object sender, EventArgs e)
    {
        Random random = new();
        _drawningContainerShip = new DrawningContainerShip();
        _drawningContainerShip.Init(random.Next(100, 300), random.Next(1000, 3000),
            Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)),
            Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)),
            Convert.ToBoolean(random.Next(0, 2)), Convert.ToBoolean(random.Next(0, 2)));
        _drawningContainerShip.SetPictureSize(pictureBoxContainerShip.Width, pictureBoxContainerShip.Height);
        _drawningContainerShip.SetPosition(random.Next(10, 100), random.Next(10, 100));
        Draw();
    }

    /// <summary>
    /// Перемещение объекта по форме (нажатие кнопок навигации)
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ButtonMove_Click(object sender, EventArgs e)
    {
        if (_drawningContainerShip == null)
        {
            return;
        }

        string name = ((Button)sender)?.Name ?? string.Empty;
        bool result = false;
        switch (name)
        {
            case "buttonUp":
                result = _drawningContainerShip.MoveTransport(DirectionType.Up);
                break;
            case "buttonDown":
                result = _drawningContainerShip.MoveTransport(DirectionType.Down);
                break;
            case "buttonLeft":
                result = _drawningContainerShip.MoveTransport(DirectionType.Left);
                break;
            case "buttonRight":
                result = _drawningContainerShip.MoveTransport(DirectionType.Right);
                break;
        }

        if (result)
        {
            Draw();
        }
    }
}