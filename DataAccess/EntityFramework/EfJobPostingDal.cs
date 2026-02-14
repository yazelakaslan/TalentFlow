using DataAccess.Abstract;
using DataAccess.Repositories;
using Entity.Concrete;

namespace DataAccess.EntityFramework
{
    public class EfJobPostingDal : GenericRepository<JobPosting>, IJobPostingDal
    {
        // İleride JobPosting tablosuna özel SQL sorguları (Örn: Aktif ilanlar)
        // gerekirse buraya yazılacak.
    }
}