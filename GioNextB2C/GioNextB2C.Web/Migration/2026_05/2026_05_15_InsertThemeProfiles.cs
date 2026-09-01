using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_15_InsertThemeProfiles : MigrationBase
    {
        public override string GetName() => "_2026_05_15_InsertThemeProfiles";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'natrav1','Natra V1 (klasik)','#0d6efd','#6c757d','#198754','#212529','#ffffff','Roboto, sans-serif','rounded','sticky','solid',0,1,1 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='natrav1');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'marketv1','Market V1','#ff6900','#1a1a1a','#ffd60a','#212529','#ffffff','Inter, sans-serif','square','solid','solid',0,1,2 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='marketv1');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'marketv2','Market V2','#0066cc','#222222','#00c389','#212529','#f8f9fa','Inter, sans-serif','rounded','sticky','solid',0,1,3 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='marketv2');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'otov1','Oto V1','#d50000','#1a1a1a','#ffd700','#212529','#ffffff','Roboto, sans-serif','square','solid','solid',0,1,4 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='otov1');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'modern-fashion','Modern Fashion','#000000','#ffffff','#d4af37','#1a1a1a','#fafafa','Inter, sans-serif','pill','transparent','minimal',0,1,5 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='modern-fashion');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'marketplace-grid','Marketplace Grid','#ff9900','#232f3e','#f3a847','#0f1111','#ffffff','Amazon Ember, Helvetica, Arial, sans-serif','square','sticky','solid',0,1,6 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='marketplace-grid');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'dark-luxury','Dark Luxury','#d4af37','#0a0a0a','#c0a065','#f5f5f5','#0a0a0a','Playfair Display, serif','pill','transparent','solid',1,1,7 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='dark-luxury');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'mobile-first','Mobile First','#5e35b1','#ede7f6','#7c4dff','#1a1a1a','#ffffff','Inter, sans-serif','rounded','sticky','minimal',0,1,8 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='mobile-first');
INSERT INTO `ThemeProfile` (`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`IsActive`,`SortOrder`)
SELECT 'bento-modern','Bento Modern','#1d1d1f','#86868b','#0066cc','#1d1d1f','#ffffff','SF Pro Display, Inter, sans-serif','pill','transparent','minimal',0,1,9 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `ThemeProfile` WHERE `Code`='bento-modern');";
        }
    }
}
