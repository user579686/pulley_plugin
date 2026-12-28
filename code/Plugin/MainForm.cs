namespace Plugin
{
    using System;
    using System.Drawing;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    using Core;

    //TODO: XML-comments
    public sealed class MainForm : Form
    {
        private readonly IPulleyBuilder _builder;

        private readonly NumericUpDown _outerDiameter = new NumericUpDown();

        private readonly NumericUpDown _holeDiameter = new NumericUpDown();

        private readonly NumericUpDown _thickness = new NumericUpDown();

        private readonly NumericUpDown _grooveWidth = new NumericUpDown();

        private readonly NumericUpDown _grooveDepth = new NumericUpDown();

        private readonly Label _errorLabel = new Label();

        private readonly Button _buildButton = new Button();

        private readonly ToolTip _toolTip = new ToolTip();

        public MainForm(IPulleyBuilder builder)
        {
            _builder = builder ?? throw new ArgumentNullException(nameof(builder));

            Text = "Шкив";
            ClientSize = new Size(420, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            int y = 15;
            AddRow("Внешний диаметр D, мм", _outerDiameter, ref y, "от 80 до 300");
            AddRow("Диаметр отверстия d, мм", _holeDiameter, ref y, "от 10 до 70");
            AddRow("Общая толщина H, мм", _thickness, ref y, "от 20 до 60");
            AddRow("Ширина паза W, мм", _grooveWidth, ref y, "от 8 до 20");
            AddRow("Глубина паза h, мм", _grooveDepth, ref y, "от 5 до 15");

            _errorLabel.SetBounds(15, y + 5, 390, 90);
            _errorLabel.ForeColor = Color.Firebrick;
            Controls.Add(_errorLabel);

            _buildButton.Text = "Построить";
            _buildButton.SetBounds(255, 285, 150, 30);
            _buildButton.Click += BuildButton_Click;
            Controls.Add(_buildButton);

            SetControlValues(new PulleyParameters());
            UpdateValidation();
        }

        private void AddRow(string caption, NumericUpDown input, ref int y, string hint)
        {
            //TODO: RSDN
            Controls.Add(new Label { Text = caption, AutoSize = true, Location = new Point(15, y + 4) });

            input.Location = new Point(250, y);
            input.Width = 150;
            input.Minimum = 1;
            input.Maximum = 1000;
            input.DecimalPlaces = 0;
            input.ValueChanged += (sender, args) => UpdateValidation();
            _toolTip.SetToolTip(input, hint);
            Controls.Add(input);

            y += 32;
        }

        private void SetControlValues(PulleyParameters parameters)
        {
            _outerDiameter.Value = (decimal)parameters.OuterDiameter;
            _holeDiameter.Value = (decimal)parameters.HoleDiameter;
            _thickness.Value = (decimal)parameters.Thickness;
            _grooveWidth.Value = (decimal)parameters.GrooveWidth;
            _grooveDepth.Value = (decimal)parameters.GrooveDepth;
        }

        private PulleyParameters CreateParametersFromControls()
        {
            return new PulleyParameters
            {
                OuterDiameter = (double)_outerDiameter.Value,
                HoleDiameter = (double)_holeDiameter.Value,
                Thickness = (double)_thickness.Value,
                GrooveWidth = (double)_grooveWidth.Value,
                GrooveDepth = (double)_grooveDepth.Value,
            };
        }

        private void UpdateValidation()
        {
            var errors = CreateParametersFromControls().Validate();
            //TODO: RSDN
            _errorLabel.Text = string.Join(Environment.NewLine, errors.Select(error => error.Message));
        }

        private async void BuildButton_Click(object? sender, EventArgs args)
        {
            await BuildModelAsync();
        }

        private async Task BuildModelAsync()
        {
            var parameters = CreateParametersFromControls();
            var errors = parameters.Validate();
            if (errors.Count > 0)
            {
                //TODO: RSDN
                ShowError(string.Join(Environment.NewLine, errors.Select(error => error.Message)));
                return;
            }

            _buildButton.Enabled = false;
            try
            {
                await _builder.BuildAsync(parameters);
            }
            catch (Exception exception)
            {
                ShowError(exception.Message);
            }
            finally
            {
                _buildButton.Enabled = true;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка построения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
