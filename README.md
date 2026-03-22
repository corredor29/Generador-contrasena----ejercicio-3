# Generador de contraseñas seguras (C#)

## Descripción

Este programa en C# para consola genera contraseñas aleatorias seguras cumpliendo una serie de reglas definidas.

La contraseña generada es completamente aleatoria y cumple con criterios mínimos de seguridad.

---

## Requisitos de la contraseña

Cada contraseña generada debe:

* Tener una longitud entre **15 y 87 caracteres**
* Contener al menos:

  * Una letra mayúscula
  * Una letra minúscula
  * Un número
  * Un carácter especial

### Caracteres especiales permitidos

```
! @ # $ % & * ? + = - /
```

---

## Funcionamiento

El programa:

1. Define grupos de caracteres (mayúsculas, minúsculas, números y especiales).
2. Genera una longitud aleatoria entre 15 y 87.
3. Asegura que la contraseña tenga al menos un carácter de cada tipo.
4. Completa la contraseña con caracteres aleatorios.
5. Mezcla los caracteres para evitar patrones predecibles.
6. Muestra la contraseña en consola.

---

## Ejemplo de salida

```
A9f@kL2#pQx7&zT1!
```

---

## Tecnologías usadas

* C#
* .NET
* Consola

---

## Autor

Felipe Corredor
Ejercicio de generación de contraseñas seguras