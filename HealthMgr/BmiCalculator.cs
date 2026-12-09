namespace HealthMgr
{
    public class BmiCalculator
    {
        public int Weight { get; set; }
        public int Height { get; set; }
        public float BMI
        {
            get
            {
                return Calculate();
            }
        }


        public float Calculate()
        {
            float result = 0;
            float height = Height / 100f;
            result = Weight / (height * height);

            return result;
        }

        public static string GetHealthAdvice(float bmi)
        {
            if (!float.IsFinite(bmi) || bmi <= 0)
                return string.Empty;
            if (bmi < 18.5f)
                return "體重過輕：建議均衡飲食，攝取足夠營養，並諮詢醫師或營養師。";
            if (bmi < 24f)
                return "健康體重：建議維持均衡飲食與規律運動。";
            if (bmi < 27f)
                return "體重過重：建議調整飲食，增加規律運動，逐步管理體重。";

            return "肥胖：建議諮詢醫師或營養師，制定合適的飲食與運動計畫。";
        }
    }
}