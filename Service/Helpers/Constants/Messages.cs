namespace Service.Helpers.Constants;

public static class Messages
{
    // Yoxlama xətaları
    public const string InvalidId = "Id müsbət tam ədəd olmalıdır.";
    public const string NameEmpty = "Ad boş ola bilməz.";
    public const string NameTooLongFormat = "Ad ən çox {0} simvol ola bilər.";
    public const string NameNegative = "Ad mənfi ədəd ola bilməz.";
    public const string CountNegative = "Say mənfi ola bilməz.";
    public const string PriceNegative = "Qiymət mənfi ola bilməz.";
    public const string SearchTextEmpty = "Axtarış mətni boş ola bilməz.";
    public const string CategoryNameEmpty = "Kateqoriya adı boş ola bilməz.";
    public const string CategoryNameOnlyDigits = "Kateqoriya adında ən azı bir hərf olmalıdır.";
    public const string ProductNameOnlyDigits = "Məhsul adında ən azı bir hərf olmalıdır.";

    // Tapılmadı xətaları
    public const string CategoryNotFound = "Bu Id ilə kateqoriya tapılmadı.";
    public const string ProductNotFound = "Bu Id ilə məhsul tapılmadı.";
    public const string CategoryNameNotFound = "Bu adda kateqoriya tapılmadı.";

    // Biznes qaydası
    public const string CategoryHasProducts = "Bu kateqoriyaya aid məhsullar var, silmək olmaz. Əvvəlcə həmin məhsulları silin.";
    public const string CategoryNameExists = "Bu adda kateqoriya artıq var.";
    public const string ProductNameExists = "Bu adda məhsul artıq var.";

    // Siyahı boşdur / nəticə yoxdur
    public const string CategoryListEmpty = "Heç bir kateqoriya yoxdur.";
    public const string ProductListEmpty = "Heç bir məhsul yoxdur.";
    public const string NoCategoryFound = "Axtarışa uyğun kateqoriya tapılmadı.";
    public const string NoProductFound = "Axtarışa uyğun məhsul tapılmadı.";
    public const string NoCategoriesYet = "Əvvəlcə ən azı bir kateqoriya yaradın.";
    public const string CategoryHasNoProducts = "Bu kateqoriyada məhsul yoxdur.";

    // Uğur mesajları
    public const string CategoryCreated = "Kateqoriya yaradıldı. Id: ";
    public const string CategoryUpdated = "Kateqoriya yeniləndi.";
    public const string CategoryDeleted = "Kateqoriya silindi.";
    public const string ProductCreated = "Məhsul yaradıldı. Id: ";
    public const string ProductUpdated = "Məhsul yeniləndi.";
    public const string ProductDeleted = "Məhsul silindi.";

    // Konsol
    public const string InvalidNumberFormat = "Yanlış format! Düzgün rəqəm daxil edin.";
    public const string InvalidChoice = "Belə bir seçim yoxdur. 0-15 arası rəqəm daxil edin.";
    public const string UnexpectedError = "Gözlənilməz xəta baş verdi. Yenidən cəhd edin.";
}