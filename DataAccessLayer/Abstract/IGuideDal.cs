using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IGuideDal:IGenericDal<Guide>
    {
        void ChangeToTrueByGuide(int id);//1.yol
        void ChangeToFalseByGuide(int id);//1.yol
        void ChangeToByGuide(int id);//2.yol
    }
}
