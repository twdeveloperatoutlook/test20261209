using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebBMI.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    public float BmiResult = 0;
    public string HealthAdvice { get; private set; } = string.Empty;

    [BindProperty]
    public int fieldHeight { get; set; }
    [BindProperty]
    public int fieldWeight { get; set; }

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {

    }

    public void OnPostCalculate()
    {
        if (!ModelState.IsValid || fieldHeight <= 0 || fieldWeight <= 0)
        {
            ModelState.AddModelError(string.Empty, "輸入錯誤：身高與體重必須為正整數。");
            return;
        }

        HealthMgr.BmiCalculator bc = new HealthMgr.BmiCalculator();

        bc.Height = fieldHeight;
        bc.Weight = fieldWeight;

        BmiResult = bc.Calculate();
        HealthAdvice = HealthMgr.BmiCalculator.GetHealthAdvice(BmiResult);
    }
}
