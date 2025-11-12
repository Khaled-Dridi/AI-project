using UnityEngine;

public class CellHunter : CellBase<StaminaHunter, SplitHunter>
{
    public Digest digestion;
    public override void Start()
    {
        base.Start();
        digestion.InitializeDigestion();
    }
    public void Eat()
    {
        /// <summary>
        /// Regenerate stamina and increase split if not digesting else just increase digestion
        /// </summary>
        if (!digestion.IsDigesting())
        {
            Stamina.RegenerateStamina();
            Split.IncreaseSplit();
        }
        digestion.StartDigestion();
    }
    public override void OnAttack()
    {
        base.OnAttack();
        //if the cell that i attacked died eat it 
    }
    void Update()
    {
        if(Stamina.IsStaminaDepleted())
        {
           Health.Die();
        }
        if (digestion.IsDigesting())
        {
            digestion.DepleteDigestion();
        }
        Stamina.DepleteStamina();
    }
}