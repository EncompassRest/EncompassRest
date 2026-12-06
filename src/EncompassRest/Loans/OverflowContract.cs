namespace EncompassRest.Loans
{
    /// <summary>
    /// OverflowContract
    /// </summary>
    public sealed partial class OverflowContract : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<string?>? _coordinateBottom;
        private DirtyValue<string?>? _coordinateLeft;
        private DirtyValue<string?>? _coordinateRight;
        private DirtyValue<string?>? _coordinateTop;
        private DirtyValue<string?>? _originalText;
        private DirtyValue<int?>? _pageNumber;
        private DirtyValue<string?>? _templateFieldName;

        /// <summary>
        /// OverflowContract CoordinateBottom
        /// </summary>
        public string? CoordinateBottom { get => _coordinateBottom; set => SetField(ref _coordinateBottom, value); }

        /// <summary>
        /// OverflowContract CoordinateLeft
        /// </summary>
        public string? CoordinateLeft { get => _coordinateLeft; set => SetField(ref _coordinateLeft, value); }

        /// <summary>
        /// OverflowContract CoordinateRight
        /// </summary>
        public string? CoordinateRight { get => _coordinateRight; set => SetField(ref _coordinateRight, value); }

        /// <summary>
        /// OverflowContract CoordinateTop
        /// </summary>
        public string? CoordinateTop { get => _coordinateTop; set => SetField(ref _coordinateTop, value); }

        /// <summary>
        /// OverflowContract OriginalText
        /// </summary>
        public string? OriginalText { get => _originalText; set => SetField(ref _originalText, value); }

        /// <summary>
        /// OverflowContract PageNumber
        /// </summary>
        public int? PageNumber { get => _pageNumber; set => SetField(ref _pageNumber, value); }

        /// <summary>
        /// OverflowContract TemplateFieldName
        /// </summary>
        public string? TemplateFieldName { get => _templateFieldName; set => SetField(ref _templateFieldName, value); }
    }
}