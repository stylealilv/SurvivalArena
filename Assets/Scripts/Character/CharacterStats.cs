
using UnityEngine;
using TMPro;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(CharacterHealth))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CharacterClassHandler))]
[RequireComponent(typeof(WeaponInventory))]
public class CharacterStats : MonoBehaviour
{
    private CharacterData characterData;

    private CharacterMovement movement;
    private CharacterHealth health;
    private SpriteRenderer spriteRenderer;
    private CharacterClassHandler classHandler;
    private WeaponInventory weaponInventory;


    public CharacterData Data => characterData;

    private void Awake()
    {
        movement = GetComponent<CharacterMovement>();
        health = GetComponent<CharacterHealth>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        classHandler = GetComponent<CharacterClassHandler>();
        weaponInventory = GetComponent<WeaponInventory>();

        Transform speedTransform = transform.Find("SpeedText");


    }

    public void Initialize(CharacterData data)
    {
        if (data == null)
        {
            Debug.LogError("CharacterData is NULL!");
            return;
        }

        characterData = data;

        spriteRenderer.sprite = characterData.characterSprite;

        Debug.Log("SpriteRenderer after assign: " + spriteRenderer.sprite);

        movement.SetMoveSpeed(characterData.moveSpeed);
        health.SetMaxHP(characterData.maxHP);


        classHandler.Initialize(characterData);
        weaponInventory.Initialize(characterData);

        Debug.Log("Character initialized successfully!");
    }
}
