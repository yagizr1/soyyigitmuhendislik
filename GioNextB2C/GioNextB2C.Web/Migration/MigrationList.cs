using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Web.Migration._2022_06;
using GioNextB2C.Web.Migration._2022_03;
using GioNextB2C.Web.Migration._2022_07;
using GioNextB2C.Web.Migration._2025_01;
using GioNextB2C.Web.Migration._2026_05;
using GioNextB2C.Web.Migration._2026_06;
using GioNextB2C.Web.Migration._2026_08;
using GioNextB2C.Web.Migration._2026_09;

namespace GioNextB2C.Web.Migration
{
    public class MigrationList
    {
        public MigrationList()
        {

        }

        public static List<MigrationBase> GetMigrations()
        {
            return new List<MigrationBase>
            {
                //new _2022_03_06_CreateMigrationHistoryTable(),
                new _2020_03_13_CreateProductTable(),
                new _2022_03_13_CreateNonCluestedInfexForProductTable(),
                new _2022_03_13_CreateCategoriesTable(),
                new _2022_03_13_CreateTeknikTipTable(),
                new _2022_03_13_CreateBrandingTable(),
                new _2022_03_19_CreateModellerTable(),
                new _2022_03_19_CreateAlternatifTable(),
                new _2022_03_19_CreateResimTable(),
                new _2022_03_19_CreateUserTable(),
                new _2022_03_19_CreateOrderHTable(),
                new _2022_03_19_CreateOrderTable(),
                new _2022_03_19_CreateCityTable(),
                new _2022_03_19_CreateDistrictTable(),
                new _2022_03_19_CreateBannerTable(),
                new _2022_03_19_CreateSettingsTable(),
                new _2022_03_19_CreatePageTable(),
                new _2022_03_19_CreateBankTable(),
                new _2022_03_19_CreateKargoTable(),
                new _2022_03_19_CreateBasketLineTable(),
                new _2022_03_19_CreateOrderMailAddressTable(),
                new _2022_03_19_CreateMailLogTable(),
                new _2022_03_20_InsertCities(),
                new _2022_03_20_InsertDistricts(),
                new _2022_03_22_InsertDefaultUser(),
                new _2022_03_22_InsertPages(),
                new _2022_03_22_InsertDefaultSetting(),
                //new _2022_03_25_UpdateUserPasswords(),
                new _2022_03_25_DropN11CategoriesTable(),
                new _2022_06_13_AlterSettingsTable(),
                new _2022_06_13_UpdateSettingsTable(),
                new _2022_06_18_CreateSearchKeywordTable(),
                new _2022_06_18_CreateSearchKeywordMapTable(),
                new _2022_07_16_CreateProductImagesTable(),
                new _2022_07_16_CreateNonClusteredIndexForProductImagesTable(),
                new _2022_07_16_ProductImagesConvertion(),
                new _2025_01_15_UpdateThemeToNatrav1(),
                new _2025_03_11_AddMarkaLogoToBranding(),
                new _2025_03_11_AddUserProfileImageToUser(),

                // 2026_05 — AI-destekli e-ticaret + dinamik içerik + tema
                new _2026_05_10_CreateThemeProfileTable(),
                new _2026_05_10_CreateSliderTable(),
                new _2026_05_10_CreateAnnouncementTable(),
                new _2026_05_10_CreateHeroBlockTable(),
                new _2026_05_10_CreateBlogPostTable(),
                new _2026_05_10_CreateBlogTagTables(),
                new _2026_05_10_CreateLookbookTables(),
                new _2026_05_10_CreateProductGalleryImageTable(),

                new _2026_05_11_CreateWishlistTable(),
                new _2026_05_11_CreateCouponTable(),
                new _2026_05_11_CreateProductReviewTable(),
                new _2026_05_11_CreateStockMovementTable(),

                new _2026_05_12_CreateAiChatHistoryTable(),
                new _2026_05_12_CreateAiContentSuggestionTable(),
                new _2026_05_12_CreateProductEmbeddingTable(),
                new _2026_05_12_CreateRecommendationLogTable(),

                new _2026_05_13_CreateRolePermissionTables(),
                new _2026_05_13_CreateAuditLogTable(),
                new _2026_05_13_CreateAdminNotificationTable(),

                new _2026_05_14_AlterBannerExtend(),
                new _2026_05_14_AlterPageExtend(),
                new _2026_05_14_AlterProductsExtend(),
                new _2026_05_14_AlterSettingsExtend(),
                new _2026_05_14_AlterBasketLineAndOrderHCoupon(),
                new _2026_05_14_AlterUserExtend(),

                new _2026_05_15_SeedRolesAndAdminRole(),
                new _2026_05_15_InsertThemeProfiles(),
                new _2026_05_16_SeedPermissions(),
                new _2026_05_17_CreateSupportMessageTable(),
                new _2026_05_18_CreateCatalogExtensionTables(),
                new _2026_05_19_CreatePaymentProviderTable(),
                new _2026_05_19_SeedPaymentProviders(),
                new _2026_05_20_AlterColorSwatchGroupExtend(),
                new _2026_05_21_AlterProductVariantSectorFields(),
                new _2026_05_22_CreateShippingRateAndExclusion(),
                new _2026_05_23_Insert10NewThemeProfiles(),
                new _2026_05_24_Insert11SectorThemeProfiles(),
                new _2026_05_25_FixCorruptedPageNames(),
                new _2026_05_25_FixThemeContrastAndConsolidate(),
                new _2026_05_26_AlterBasketLineVariant(),
                new _2026_06_15_AlterUserAddBillingFields(),
                new _2026_06_15_AlterSettingsAddCartBehavior(),
                new _2026_06_15_AlterSettingsAddFeaturedConfig(),
                new _2026_06_16_AlterSettingsAddFilterConfig(),
                new _2026_06_16_AlterSettingsAddSearchSuggest(),
                new _2026_06_17_AddPuanSystem(),
                new _2026_06_17_ResetAdminPassword(),
                new _2026_06_17_ResetAdminPassword_Fix(),
                new _2026_06_17_AddNotificationSystem(),
                new _2026_06_17_AddAnalyticsSystem(),
                new _2026_06_17_AddProductMultiLang(),
                new _2026_06_17_AddCompanyMultiLang(),
                new _2026_06_17_AddProductMultiLang_v2(),
                new _2026_06_17_AddCompanyMultiLang_v2(),
                new _2026_06_17_AddProductMultiLang_v3(),
                new _2026_06_17_AddCompanyMultiLang_v3(),
                new _2026_06_17_AddProductMultiLang_v4(),
                new _2026_06_17_AddCompanyMultiLang_v4(),
                new _2026_06_17_AddMultiLang_v5(),
                new _2026_06_18_AddLogoSmallAboutText_v2(),
                new _2026_06_18_AddLogoSmallAboutText_v3(),
                new _2026_08_30_AlterOrderVariant(),
                new _2026_08_31_FixBrandingNullId(),
                new _2026_09_01_MergeWebAndB2CCatalog(),
                new _2026_09_01_MapWebCategoriesToB2C(),
                new _2026_09_02_CreateTeklifTalepTable(),
                new _2026_09_04_CreateProductAlternativesTable(),
            };
        }
    }
}
