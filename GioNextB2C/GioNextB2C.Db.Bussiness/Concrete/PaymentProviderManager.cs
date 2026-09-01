using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;
namespace GioNextB2C.Db.Bussiness.Concrete {
    public class PaymentProviderManager : IPaymentProviderService {
        private readonly IPaymentProviderDal _paymentProviderDal;
        public PaymentProviderManager(IPaymentProviderDal d) { _paymentProviderDal = d; }
        public List<PaymentProvider> GetAll() => _paymentProviderDal.GetList();
    }
}
