using System;
using EncompassRest.Schema;

namespace EncompassRest.Loans
{
    internal sealed class CustomLoanField : LoanField
    {
        private bool IsStringField => Descriptor is NonStandardFieldDescriptor && Descriptor.Format == LoanFieldFormat.STRING;

        public override object? Value
        {
            get
            {
                var customField = Loan.CustomFields.GetById(FieldId);
                if (customField != null)
                {
                    // Encompass echoes dateValue/numericValue for string custom fields that look like dates or numbers.
                    // Updates only accept stringValue, so a string field must keep using that value.
                    if (!IsStringField && customField.DateValue.HasValue)
                    {
                        return customField.DateValue;
                    }
                    if (!IsStringField && customField.NumericValue.HasValue)
                    {
                        return customField.NumericValue;
                    }
                    return customField.StringValue;
                }
                return null;
            }
            set
            {
                if (value is LoanField loanField)
                {
                    value = loanField.Value;
                }

                var customField = Loan.CustomFields.GetById(FieldId);
                if (customField == null)
                {
                    customField = new CustomField { FieldName = FieldId };
                    Loan.CustomFields.Add(customField);
                }
                if (IsStringField)
                {
                    customField.StringValue = value?.ToString();
                    if (customField._dateValue != null)
                    {
                        customField._dateValue.Dirty = false;
                    }
                    if (customField._numericValue != null)
                    {
                        customField._numericValue.Dirty = false;
                    }
                    return;
                }
                if (customField.DateValue.HasValue || customField._dateValue?.Dirty == true)
                {
                    customField.DateValue = value != null ? Convert.ToDateTime(value) : (DateTime?)null;
                    customField.StringValue = value?.ToString();
                    customField._stringValue!.Dirty = false;
                }
                else if (customField.NumericValue.HasValue || customField._numericValue?.Dirty == true)
                {
                    customField.NumericValue = value != null ? Convert.ToDecimal(value) : (decimal?)null;
                    customField.StringValue = value != null ? FormattedValue : null;
                    customField._stringValue!.Dirty = false;
                }
                else if (customField.StringValue != null || customField._stringValue?.Dirty == true)
                {
                    customField.StringValue = value?.ToString();
                }
                else
                {
                    switch (value)
                    {
                        case null:
                            customField.StringValue = null;
                            break;
                        case string str:
                            customField.StringValue = str;
                            break;
                        case DateTime dateTime:
                            customField.DateValue = dateTime;
                            break;
                        default:
                            customField.NumericValue = Convert.ToDecimal(value);
                            break;
                    }
                }
            }
        }

        internal CustomLoanField(FieldDescriptor descriptor, Loan loan)
            : base(descriptor, loan)
        {
        }

        public override string? ToString()
        {
            var customField = Loan.CustomFields.GetById(FieldId);
            if (customField != null)
            {
                if (customField.StringValue != null)
                {
                    return customField.StringValue;
                }
                if (customField.DateValue.HasValue)
                {
                    return customField.DateValue.ToString();
                }
                if (customField.NumericValue.HasValue)
                {
                    return customField.NumericValue.ToString();
                }
            }
            return null;
        }
    }
}