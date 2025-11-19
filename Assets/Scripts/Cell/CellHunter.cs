using UnityEngine;

public class CellHunter : CellBase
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
            digestion.StartDigestion();
            stamina.RegenerateStamina();
            //Split.IncreaseSplit();
        }
       
    }
    public override void OnAttack(GameObject attackedCell)
    {
        base.OnAttack(attackedCell);
         attackedCell.GetComponent<CellBase>().health.TakeDamage(
                attackedCell.gameObject.GetComponent<CellBase>().cellDamage);
        //if the cell that i attacked died eat it 
        if(attackedCell.GetComponent<CellBase>().health.currentHealth  <=0)
        {
            Eat();
        }
    }
    void Update()
    {
        if(stamina.IsStaminaDepleted())
        {
           health.Die();
        }
        if (digestion.IsDigesting())
        {
            digestion.DepleteDigestion();
        }
        stamina.DepleteStamina();
    }
}