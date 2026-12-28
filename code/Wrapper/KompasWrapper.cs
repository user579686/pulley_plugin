namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using System.Runtime.Versioning;

    using Core;
    using Kompas6API5;

    //TODO: XML-comments
    [SupportedOSPlatform("windows")]
    internal sealed class KompasWrapper : IKompasWrapper
    {
        private const short PlaneXoy = 1;

        private const short Sketch = 5;

        private const short PlaneOffset = 14;

        private const short BaseExtrusion = 24;

        private const short CutExtrusion = 26;

        private const short Blind = 0;

        private const short BothDirections = 2;

        private const short ShadedView = 3;

        private const short NormalDirection = 0;

        private const int TopPart = -1;

        private const int MainLineStyle = 1;

        private const double GrooveRingMargin = 5;

        private const int ObjectUnavailable = unchecked((int)0x800401E3);

        private KompasObject? _application;

        private ksDocument3D? _document;

        private ksPart? _part;

        public void Connect()
        {
            var type = Type.GetTypeFromProgID("KOMPAS.Application.5")
                ?? throw new InvalidOperationException(
                    "КОМПАС-3D не найден. Установите КОМПАС-3D v25 и повторите попытку.");
            Guid classId = type.GUID;
            int result = GetActiveObject(ref classId, IntPtr.Zero, out object? instance);
            if (result == ObjectUnavailable)
            {
                instance = Activator.CreateInstance(type);
            }
            else
            {
                Marshal.ThrowExceptionForHR(result);
            }

            var application = Require<KompasObject>(instance, "интерфейс приложения API 5");
            _application = application;
            Run("показ окна КОМПАС-3D", () => { application.Visible = true; });
            Run("активация API КОМПАС-3D", () => { application.ActivateControllerAPI(); });
        }

        public void CreateDocument()
        {
            if (_application == null)
            {
                Connect();
            }

            Run("создание документа детали", () =>
            {
                var document = Require<ksDocument3D>(_application!.Document3D(), "новый документ 3D");
                Check(document.Create(false, true), "создание видимой детали");
                _part = Require<ksPart>(document.GetPart(TopPart), "главный компонент детали");
                _document = document;
            });
        }

        public void BuildPulleyGeometry(PulleyParameters pulley)
        {
            EnsureDocument();
            ArgumentNullException.ThrowIfNull(pulley);

            Run("построение шкива", () =>
            {
                ksEntity planeXoy = Require<ksEntity>(_part!.GetDefaultEntity(PlaneXoy), "плоскость XOY");

                ksEntity bodySketch = DrawSketch(planeXoy, drawing =>
                {
                    Check(drawing.ksCircle(0, 0, pulley.OuterDiameter / 2, MainLineStyle) != 0, "окружность диска");
                    Check(drawing.ksCircle(0, 0, pulley.HoleDiameter / 2, MainLineStyle) != 0, "отверстие диска");
                });

                ksEntity extrusion = Require<ksEntity>(_part!.NewEntity(BaseExtrusion), "базовая операция");
                var extrusionDefinition = Require<ksBaseExtrusionDefinition>(
                    extrusion.GetDefinition(),
                    "параметры выдавливания");
                Check(extrusionDefinition.SetSketch(bodySketch), "эскиз выдавливания");
                extrusionDefinition.directionType = NormalDirection;
                Check(extrusionDefinition.SetSideParam(true, Blind, pulley.Thickness, 0, false), "толщина шкива");
                Check(extrusion.Create(), "создание выдавливания диска");

                ksEntity middlePlane = Require<ksEntity>(_part!.NewEntity(PlaneOffset), "смещённая плоскость");
                var planeDefinition = Require<ksPlaneOffsetDefinition>(
                    middlePlane.GetDefinition(),
                    "параметры смещённой плоскости");
                planeDefinition.direction = true;
                planeDefinition.offset = pulley.Thickness / 2;
                Check(planeDefinition.SetPlane(planeXoy), "базовая плоскость смещения");
                Check(middlePlane.Create(), "создание смещённой плоскости");

                ksEntity grooveSketch = DrawSketch(middlePlane, drawing =>
                {
                    Check(
                        drawing.ksCircle(0, 0, (pulley.OuterDiameter / 2) + GrooveRingMargin, MainLineStyle) != 0,
                        "внешняя окружность паза");
                    Check(
                        drawing.ksCircle(0, 0, (pulley.OuterDiameter / 2) - pulley.GrooveDepth, MainLineStyle) != 0,
                        "внутренняя окружность паза");
                });

                ksEntity cut = Require<ksEntity>(_part!.NewEntity(CutExtrusion), "операция выреза");
                var cutDefinition = Require<ksCutExtrusionDefinition>(
                    cut.GetDefinition(),
                    "параметры выреза");
                Check(cutDefinition.SetSketch(grooveSketch), "эскиз паза");
                cutDefinition.directionType = BothDirections;
                Check(cutDefinition.SetSideParam(true, Blind, pulley.GrooveWidth / 2, 0, false), "паз вперёд");
                Check(cutDefinition.SetSideParam(false, Blind, pulley.GrooveWidth / 2, 0, false), "паз назад");
                Check(cut.Create(), "вырезание паза");
            });
        }

        public void FinishModel()
        {
            EnsureDocument();
            Run("режим отображения модели", () => { _document!.drawMode = ShadedView; });
        }

        public void SaveModel(string filePath)
        {
            EnsureDocument();
            Run("сохранение модели", () => { Check(_document!.SaveAs(filePath), $"сохранение в «{filePath}»"); });
        }

        [DllImport("oleaut32.dll", ExactSpelling = true)]
        private static extern int GetActiveObject(
            ref Guid classId,
            IntPtr reserved,
            [MarshalAs(UnmanagedType.IUnknown)] out object? instance);

        private static T Require<T>(object? value, string what)
            where T : class
        {
            return value as T
                ?? throw new InvalidOperationException($"КОМПАС не предоставил объект: {what}.");
        }

        private static void Check(bool success, string operation)
        {
            if (!success)
            {
                throw new InvalidOperationException($"КОМПАС отклонил операцию: {operation}.");
            }
        }

        private static void Run(string stage, Action action)
        {
            try
            {
                action();
            }
            catch (COMException exception)
            {
                throw new InvalidOperationException($"Ошибка на этапе «{stage}»: {exception.Message}", exception);
            }
        }

        private void EnsureDocument()
        {
            if (_part == null)
            {
                throw new InvalidOperationException("Документ не создан: сначала вызовите CreateDocument().");
            }
        }

        private ksEntity DrawSketch(ksEntity plane, Action<ksDocument2D> draw)
        {
            ksEntity sketch = Require<ksEntity>(_part!.NewEntity(Sketch), "эскиз");
            var definition = Require<ksSketchDefinition>(sketch.GetDefinition(), "параметры эскиза");
            Check(definition.SetPlane(plane), "назначение плоскости эскиза");
            Check(sketch.Create(), "создание эскиза");
            var drawing = Require<ksDocument2D>(definition.BeginEdit(), "редактор эскиза");
            draw(drawing);
            Check(definition.EndEdit(), "завершение эскиза");
            return sketch;
        }
    }
}
