using UnityEngine;

public class CellHunter : CellBase
{
    public Digest digestion;
    public override void Start()
    {
        base.Start();
        digestion.InitializeDigestion();
    }
    public override void Eat()
    {
        /// <summary>
        /// Regenerate stamina and increase split if not digesting else just increase digestion
        /// </summary>
        if (!digestion.IsDigesting())
        {
            digestion.StartDigestion();
<<<<<<< HEAD
            stamina.RegenerateStamina();
            //Split.IncreaseSplit();
=======
            Stamina.RegenerateStamina();
            Split.IncreaseSplit(); // This was commented out - now hunters can split!
>>>>>>> 4aaa251a9a143e35840221652bc8391d79f9535c
        }
    }
    public override void OnAttack(GameObject attackedCell)
    {
        base.OnAttack(attackedCell);
        attackedCell.GetComponent<CellBase>().health.TakeDamage(cellDamage);
        //if the cell that i attacked died eat it 
        if (attackedCell.GetComponent<CellBase>().health.Value <= 0)
        {
            Eat();
        }
    }
    void Update()
    {
        if (stamina.IsStaminaDepleted())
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