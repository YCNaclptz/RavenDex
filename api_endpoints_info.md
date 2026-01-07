# Punishing: Gray Raven API Endpoints Information

This document outlines the available endpoints, request methods, and expected JSON structures for the Punishing: Gray Raven API hosted at `https://pgr-api.vercel.app/api/`.

## API Base URL

`https://pgr-api.vercel.app/api/`

---

## 1. Get All Characters

*   **Endpoint:** `/`
    (Full URL: `https://pgr-api.vercel.app/api/`)
*   **Method:** `GET`
*   **Request Data:** None
*   **Response JSON Structure:**
    Returns a JSON object where each key represents a character's English "title" (e.g., "lotus", "eclipse"), and its corresponding value is a JSON object containing that character's detailed information.

    **Example Response Structure:**
    ```json
    {
      "lotus": {
        "name": "Lucia",
        "title": "Lotus",
        "rank": "B",
        "class": "Attacker",
        "element": "80% Physical / 20% Fire",
        "weapon": "Katana",
        "signature": "Lotus Berserker",
        "faction": "Gray Raven",
        "gift": "Frog Accessory",
        "serviceTime": "6 years",
        "mentalAge": "17",
        "activationDate": "15 Jun",
        "height": "165 cm",
        "weight": "48 kg",
        "vitalFluidType": "A"
      },
      "eclipse": {
        "name": "Liv",
        "title": "Eclipse",
        "rank": "B",
        "class": "Support",
        "element": "100% Physical",
        "weapon": "Levi-Gun",
        "signature": "Type-Zero",
        "faction": "Gray Raven",
        "gift": "Biosphere",
        "serviceTime": "2 years",
        "mentalAge": "16",
        "activationDate": "10 Aug",
        "height": "155 cm",
        "weight": "43 kg",
        "vitalFluidType": "O"
      },
      // ... more characters
    }
    ```

---

## 2. Get Single Character by Title

*   **Endpoint:** `/{title}`
    (Full URL Example: `https://pgr-api.vercel.app/api/lotus`)
    Replace `{title}` with the English title of the character (e.g., "lotus", "eclipse", "storm").
*   **Method:** `GET`
*   **Request Data:** None (the character's title is provided in the URL path).
*   **Response JSON Structure:**
    Returns a single JSON object containing the detailed information for the requested character.

    **Example Response Structure (for `https://pgr-api.vercel.app/api/lotus`):**
    ```json
    {
      "name": "Lucia",
      "title": "Lotus",
      "rank": "B",
      "class": "Attacker",
      "element": "80% Physical / 20% Fire",
      "weapon": "Katana",
      "signature": "Lotus Berserker",
      "faction": "Gray Raven",
      "gift": "Frog Accessory",
      "serviceTime": "6 years",
      "mentalAge": "17",
      "activationDate": "15 Jun",
      "height": "165 cm",
      "weight": "48 kg",
      "vitalFluidType": "A"
    }
    ```

---

## Weapons Information

Based on the investigation, there is no separate, dedicated API endpoint for retrieving a list of weapons. Weapon information (such as `weapon` and `signature`) is included as part of each character's data within the character endpoints described above.
