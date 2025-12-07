using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonManagement
{
    public class Person
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public Genders Gender { get; set; }
        public string GenderText
        {
            get
            {
                switch (Gender)
                {
                    case Genders.Male:
                        return "آقا";
                    case Genders.Female:
                        return "خانوم";
                    default:
                        return "نامشخص";
                }
            }
        }
        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }
        public static OperationResult ValidateNationalCode(string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode) || nationalCode.Length != 10)
            {
                return OperationResult.Failed("کد ملی باید 10 رقم باشد.");
            }


            try
            {
                char[] chArray = nationalCode.ToCharArray();
                int[] numArray = new int[chArray.Length];
                for (int i = 0; i < chArray.Length; i++)
                {
                    numArray[i] = (int)char.GetNumericValue(chArray[i]);
                }
                int num2 = numArray[9];
                switch (nationalCode)
                {
                    case "0000000000":
                    case "1111111111":
                    case "2222222222":
                    case "3333333333":
                    case "4444444444":
                    case "5555555555":
                    case "6666666666":
                    case "7777777777":
                    case "8888888888":
                    case "9999999999":
                        return OperationResult.Failed("کد ملی معتبر نیست.");

                }
                int num3 = ((((((((numArray[0] * 10) + (numArray[1] * 9)) + (numArray[2] * 8)) + (numArray[3] * 7)) + (numArray[4] * 6)) + (numArray[5] * 5)) + (numArray[6] * 4)) + (numArray[7] * 3)) + (numArray[8] * 2);
                int num4 = num3 - ((num3 / 11) * 11);
                if ((((num4 == 0) && (num2 == num4)) || ((num4 == 1) && (num2 == 1))) || ((num4 > 1) && (num2 == Math.Abs((int)(num4 - 11)))))
                {
                    return OperationResult.Success("کد ملی معتبر است.");
                }
                else
                {
                    return OperationResult.Failed("کد ملی معتبر نیست.");
                }
            }
            catch
            {
                return OperationResult.Failed("کد ملی معتبر نیست.");
            }

        }
        public OperationResult Validate()
        {
            var checkValidNationalCode = ValidateNationalCode(NationalCode);
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                return OperationResult.Failed("لطفا نام خود را وارد کنید.");
            }
            else if (string.IsNullOrWhiteSpace(LastName))
            {
                return OperationResult.Failed("لطفا نام خانوادگی خود را وارد کنید.");
            }
            else if (!checkValidNationalCode.IsSuccess)
            {
                return OperationResult.Failed(checkValidNationalCode.Message);
            }
            else if (Gender == Genders.None)
            {

                return OperationResult.Failed("لطفا جنسیت را انتخاب کنید.");
            }
            else
            {
                return OperationResult.Success("اطلاعات وارد شده معتبر است.");
            }
        }
    }
}
