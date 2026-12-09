using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IGuideService : IGenericService<Guide>
    {
        void TChangeToTrueByGuide(int id);//1.yol
        void TChangeToFalseByGuide(int id);//1.yol
        void TChangeToByGuide(int id);   //2.yol 
    }
}
