using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ums_school
{
    
        public class GradeCalculator
        {
            public double total(List<double> grades)
            {
                double totalGrade = 0;

                foreach (double grade in grades)
                {
                    totalGrade += grade;
                }

                return totalGrade;
            }

            public double avg(List<double> grades)
            {
                double totalGrade = total(grades);
                double averageGrade = totalGrade / grades.Count;

                return averageGrade;
            }

            public string appre(double averageGrade)
            {
                if (averageGrade >= 90)
                {
                    return "ممتاز";
                }
                else if (averageGrade >= 80)
                {
                    return "جيد جداً";
                }
                else if (averageGrade >= 70)
                {
                    return "جيد";
                }
                else if (averageGrade >= 60)
                {
                    return "مقبول";
                }
                else if (averageGrade >= 50)
                {
                    return "ضعيف";
                }
                else
                {
                    return "راسب";
                }
            
        }
    }
}
