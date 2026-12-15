using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 4;
    private bool EnemyCollision;
    public int currentHealth;
    public static event Action OnPlayerDeath;

    public PlayerHealthBar healthUI;

    void Start()
    {
        currentHealth = maxHealth;
        healthUI.SetMaxHearts(maxHealth);
        //GameController.OnRestart += ResetHealth;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
       enemyPatrol enemy = collision.GetComponent<enemyPatrol>();
        if (enemy)
        {
            TakeDamage(enemy.damage);
        }
    }
    /*void ResetHealth()
    {
        currentHealth = maxHealth;
        healthUI.SetMaxHearts(maxHealth);
    }*/
    private void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthUI.UpdateHearts(currentHealth);
        if(currentHealth <= 0)
        {
            OnPlayerDeath.Invoke();
        }
    }
}
