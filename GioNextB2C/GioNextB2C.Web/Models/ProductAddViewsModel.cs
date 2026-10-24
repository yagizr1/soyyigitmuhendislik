using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class ProductAddViewsModel: BaseViewModel
    {
        public Products Products { get; set; }

        public List<Products> ProductsList { get; set; }

        public List<Products> ProductsList2 { get; set; }

        public Alternatif Alternatif { get; set; }

        public List<Alternatif> AlternatifList { get; set; }

        public Resim Resim { get; set; }

        public List<Resim> Resimlist { get; set; }

        public TeknikTip TeknikTip { get; set; }

        public List<TeknikTip> TeknikTipList { get; set; }

        public Branding Branding { get; set; }

        public List<Branding> BrandingList { get; set; }

        public Model Model { get; set; }

        public List<Model> ModelList { get; set; }

        public List<Category> Categories { get; set; }

        public List<Category> Categories2 { get; set; }

        public List<Category> Categories3 { get; set; }

        public List<Category> Categories4 { get; set; }

        public List<Category> Categories5 { get; set; }

        public List<Category> Categories6 { get; set; }
        public Category Category { get; set; }

        public Stok Stok { get; set; }

        public List<Stok> StokList { get; set; }

        public Basket Basket { get; set; }

        public List<Settings> SettingsList { get; set; }

        public List<Banner> BannerList { get; set; }
    }
}
