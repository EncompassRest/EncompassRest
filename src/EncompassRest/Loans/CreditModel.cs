using EncompassRest.Loans.Enums;

namespace EncompassRest.Loans
{
    /// <summary>
    /// CreditModel
    /// </summary>
    [Entity(SerializeWholeListWhenDirty = true)]
    public sealed partial class CreditModel : DirtyExtensibleObject, IIdentifiable
    {
        private DirtyValue<StringEnumValue<Bureau>>? _bureau;
        private DirtyValue<bool?>? _entityDeleted;
        private DirtyValue<string?>? _id;
        private DirtyValue<StringEnumValue<Model>>? _model;
        private DirtyValue<string?>? _score;

        /// <summary>
        /// Loan Decision Credit Score Bureau [CREDITMODELNN03]
        /// </summary>
        public StringEnumValue<Bureau> Bureau { get => _bureau; set => SetField(ref _bureau, value); }

        /// <summary>
        /// CreditModel EntityDeleted
        /// </summary>
        public bool? EntityDeleted { get => _entityDeleted; set => SetField(ref _entityDeleted, value); }

        /// <summary>
        /// CreditModel Id
        /// </summary>
        public string? Id { get => _id; set => SetField(ref _id, value); }

        /// <summary>
        /// Loan Decision Credit Score Model [CREDITMODELNN02]
        /// </summary>
        public StringEnumValue<Model> Model { get => _model; set => SetField(ref _model, value); }

        /// <summary>
        /// Loan Decision Credit Score [CREDITMODELNN01]
        /// </summary>
        public string? Score { get => _score; set => SetField(ref _score, value); }
    }
}