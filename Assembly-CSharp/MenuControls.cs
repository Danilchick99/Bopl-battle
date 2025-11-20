using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Token: 0x02000018 RID: 24
public class MenuControls : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x060000A1 RID: 161 RVA: 0x00008CE9 File Offset: 0x00006EE9
	public InputActionAsset asset { get; }

	// Token: 0x060000A2 RID: 162 RVA: 0x00008CF4 File Offset: 0x00006EF4
	public MenuControls()
	{
		this.asset = InputActionAsset.FromJson("{\n    \"name\": \"MenuControls\",\n    \"maps\": [\n        {\n            \"name\": \"MenuMap\",\n            \"id\": \"1099b0bd-4978-4fcf-b01f-217ca1116d56\",\n            \"actions\": [\n                {\n                    \"name\": \"Move4\",\n                    \"type\": \"Value\",\n                    \"id\": \"cc074989-3fd1-4638-847d-2e59ef1ca786\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Move3\",\n                    \"type\": \"Value\",\n                    \"id\": \"c16f37ab-3f41-47c9-be13-cd95468b6dbd\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Move2\",\n                    \"type\": \"Value\",\n                    \"id\": \"6cb0d53e-e5f3-4936-adc8-4a35f6b3ea87\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Move1\",\n                    \"type\": \"Value\",\n                    \"id\": \"4a8dab64-0f16-4687-a6c1-2f2454f73b82\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Move0\",\n                    \"type\": \"Value\",\n                    \"id\": \"424cfb25-5916-4a4f-8490-19b0608ceceb\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Accept\",\n                    \"type\": \"Button\",\n                    \"id\": \"71386937-8c42-47bc-abf5-1e95ff960e54\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Back\",\n                    \"type\": \"Button\",\n                    \"id\": \"65b001f7-6ae5-47c1-82ba-65d12e0338ac\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"BackDown\",\n                    \"type\": \"Value\",\n                    \"id\": \"7f83a8e3-3dd4-4524-8187-4ab2536b2077\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"93406296-dbb5-416c-b453-6d5c43def0e8\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Accept\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"91e6efd7-4621-47a3-bee9-8ecba850ff9c\",\n                    \"path\": \"<Keyboard>/enter\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Accept\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1b4bfe07-120a-42b5-8248-e86a226f3f4b\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"GamePad\",\n                    \"action\": \"Accept\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"d5628ed3-92f5-475b-a6a0-65d22188da36\",\n                    \"path\": \"<Gamepad>/start\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"GamePad\",\n                    \"action\": \"Accept\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8ab936af-a7e0-4517-b309-2a339e206eef\",\n                    \"path\": \"<Keyboard>/escape\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Back\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"55ce20a6-f724-4d43-b380-56b7a02191c9\",\n                    \"path\": \"<Keyboard>/backspace\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Back\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ff564c82-e593-40f2-b780-d58cd1211fa0\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"GamePad\",\n                    \"action\": \"Back\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"e635b8cb-0314-42b5-b764-5f54f570464f\",\n                    \"path\": \"<Gamepad>/select\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"GamePad\",\n                    \"action\": \"Back\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2b69038a-0d8c-47c5-874a-4929ca3051a4\",\n                    \"path\": \"<Keyboard>/escape\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"BackDown\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"748d1232-6755-4e2b-94a6-ab18ca12b436\",\n                    \"path\": \"<Keyboard>/backspace\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"BackDown\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"308f0fc6-2fb0-43bf-ba72-5ccfdb15274a\",\n                    \"path\": \"<Gamepad>/select\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"BackDown\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"25658ffd-20a1-4f4d-a62d-248b814d9b02\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"BackDown\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a7b3d07e-aff9-448f-8891-43792d4ef7ff\",\n                    \"path\": \"<Gamepad>/rightStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"GamePad\",\n                    \"action\": \"Move1\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"2D Vector\",\n                    \"id\": \"ccdcb96e-32cc-49e9-9549-4503ea6864bf\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Move2\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"de5b6fa4-0d01-49e9-93e5-45cdf9fc0171\",\n                    \"path\": \"<Keyboard>/upArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"44048457-2515-4f25-b448-fef00d75dd15\",\n                    \"path\": \"<Keyboard>/downArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"d455d6f3-5ec6-4837-bc3c-8a7f213b7b13\",\n                    \"path\": \"<Keyboard>/leftArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"03d3285e-7377-4948-9dfa-1ac5671ee33c\",\n                    \"path\": \"<Keyboard>/rightArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"2D Vector\",\n                    \"id\": \"dfaca0f1-0ab2-4cb8-b177-559438ffabc7\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Move3\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"10fc90ed-164a-495e-9754-7a7671a8c228\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"031dc389-8049-47b0-b394-1dbd94627c83\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"5596e0c0-ed98-4e79-a39b-5ec3118e2ce7\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"56ffe366-5992-4461-808c-b3437fadc523\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Move3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8d2ac2cc-1c4e-40bc-89a1-ae736453990f\",\n                    \"path\": \"<Gamepad>/dpad\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"GamePad\",\n                    \"action\": \"Move0\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"c93a5ad5-3c7a-4521-843a-a466089116e9\",\n                    \"path\": \"<Gamepad>/leftStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"GamePad\",\n                    \"action\": \"Move4\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        }\n    ],\n    \"controlSchemes\": [\n        {\n            \"name\": \"GamePad\",\n            \"bindingGroup\": \"GamePad\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Gamepad>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"Keyboard\",\n            \"bindingGroup\": \"Keyboard\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Keyboard>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        }\n    ]\n}");
		this.m_MenuMap = this.asset.FindActionMap("MenuMap", true);
		this.m_MenuMap_Move4 = this.m_MenuMap.FindAction("Move4", true);
		this.m_MenuMap_Move3 = this.m_MenuMap.FindAction("Move3", true);
		this.m_MenuMap_Move2 = this.m_MenuMap.FindAction("Move2", true);
		this.m_MenuMap_Move1 = this.m_MenuMap.FindAction("Move1", true);
		this.m_MenuMap_Move0 = this.m_MenuMap.FindAction("Move0", true);
		this.m_MenuMap_Accept = this.m_MenuMap.FindAction("Accept", true);
		this.m_MenuMap_Back = this.m_MenuMap.FindAction("Back", true);
		this.m_MenuMap_BackDown = this.m_MenuMap.FindAction("BackDown", true);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00008E00 File Offset: 0x00007000
	~MenuControls()
	{
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00008E28 File Offset: 0x00007028
	public void Dispose()
	{
		UnityEngine.Object.Destroy(this.asset);
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x060000A5 RID: 165 RVA: 0x00008E35 File Offset: 0x00007035
	// (set) Token: 0x060000A6 RID: 166 RVA: 0x00008E42 File Offset: 0x00007042
	public InputBinding? bindingMask
	{
		get
		{
			return this.asset.bindingMask;
		}
		set
		{
			this.asset.bindingMask = value;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x060000A7 RID: 167 RVA: 0x00008E50 File Offset: 0x00007050
	// (set) Token: 0x060000A8 RID: 168 RVA: 0x00008E5D File Offset: 0x0000705D
	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return this.asset.devices;
		}
		set
		{
			this.asset.devices = value;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x060000A9 RID: 169 RVA: 0x00008E6B File Offset: 0x0000706B
	public ReadOnlyArray<InputControlScheme> controlSchemes
	{
		get
		{
			return this.asset.controlSchemes;
		}
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00008E78 File Offset: 0x00007078
	public bool Contains(InputAction action)
	{
		return this.asset.Contains(action);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00008E86 File Offset: 0x00007086
	public IEnumerator<InputAction> GetEnumerator()
	{
		return this.asset.GetEnumerator();
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00008E93 File Offset: 0x00007093
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00008E9B File Offset: 0x0000709B
	public void Enable()
	{
		this.asset.Enable();
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00008EA8 File Offset: 0x000070A8
	public void Disable()
	{
		this.asset.Disable();
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x060000AF RID: 175 RVA: 0x00008EB5 File Offset: 0x000070B5
	public IEnumerable<InputBinding> bindings
	{
		get
		{
			return this.asset.bindings;
		}
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00008EC2 File Offset: 0x000070C2
	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return this.asset.FindAction(actionNameOrId, throwIfNotFound);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00008ED1 File Offset: 0x000070D1
	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return this.asset.FindBinding(bindingMask, out action);
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x060000B2 RID: 178 RVA: 0x00008EE0 File Offset: 0x000070E0
	public MenuControls.MenuMapActions MenuMap
	{
		get
		{
			return new MenuControls.MenuMapActions(this);
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060000B3 RID: 179 RVA: 0x00008EE8 File Offset: 0x000070E8
	public InputControlScheme GamePadScheme
	{
		get
		{
			if (this.m_GamePadSchemeIndex == -1)
			{
				this.m_GamePadSchemeIndex = this.asset.FindControlSchemeIndex("GamePad");
			}
			return this.asset.controlSchemes[this.m_GamePadSchemeIndex];
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x060000B4 RID: 180 RVA: 0x00008F30 File Offset: 0x00007130
	public InputControlScheme KeyboardScheme
	{
		get
		{
			if (this.m_KeyboardSchemeIndex == -1)
			{
				this.m_KeyboardSchemeIndex = this.asset.FindControlSchemeIndex("Keyboard");
			}
			return this.asset.controlSchemes[this.m_KeyboardSchemeIndex];
		}
	}

	// Token: 0x04000113 RID: 275
	private readonly InputActionMap m_MenuMap;

	// Token: 0x04000114 RID: 276
	private List<MenuControls.IMenuMapActions> m_MenuMapActionsCallbackInterfaces = new List<MenuControls.IMenuMapActions>();

	// Token: 0x04000115 RID: 277
	private readonly InputAction m_MenuMap_Move4;

	// Token: 0x04000116 RID: 278
	private readonly InputAction m_MenuMap_Move3;

	// Token: 0x04000117 RID: 279
	private readonly InputAction m_MenuMap_Move2;

	// Token: 0x04000118 RID: 280
	private readonly InputAction m_MenuMap_Move1;

	// Token: 0x04000119 RID: 281
	private readonly InputAction m_MenuMap_Move0;

	// Token: 0x0400011A RID: 282
	private readonly InputAction m_MenuMap_Accept;

	// Token: 0x0400011B RID: 283
	private readonly InputAction m_MenuMap_Back;

	// Token: 0x0400011C RID: 284
	private readonly InputAction m_MenuMap_BackDown;

	// Token: 0x0400011D RID: 285
	private int m_GamePadSchemeIndex = -1;

	// Token: 0x0400011E RID: 286
	private int m_KeyboardSchemeIndex = -1;

	// Token: 0x0200017B RID: 379
	public struct MenuMapActions
	{
		// Token: 0x06000CFC RID: 3324 RVA: 0x00077FE1 File Offset: 0x000761E1
		public MenuMapActions(MenuControls wrapper)
		{
			this.m_Wrapper = wrapper;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00077FEA File Offset: 0x000761EA
		public InputAction Move4
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_Move4;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00077FF7 File Offset: 0x000761F7
		public InputAction Move3
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_Move3;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x00078004 File Offset: 0x00076204
		public InputAction Move2
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_Move2;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00078011 File Offset: 0x00076211
		public InputAction Move1
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_Move1;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x0007801E File Offset: 0x0007621E
		public InputAction Move0
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_Move0;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0007802B File Offset: 0x0007622B
		public InputAction Accept
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_Accept;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x00078038 File Offset: 0x00076238
		public InputAction Back
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_Back;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00078045 File Offset: 0x00076245
		public InputAction BackDown
		{
			get
			{
				return this.m_Wrapper.m_MenuMap_BackDown;
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00078052 File Offset: 0x00076252
		public InputActionMap Get()
		{
			return this.m_Wrapper.m_MenuMap;
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0007805F File Offset: 0x0007625F
		public void Enable()
		{
			this.Get().Enable();
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0007806C File Offset: 0x0007626C
		public void Disable()
		{
			this.Get().Disable();
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00078079 File Offset: 0x00076279
		public bool enabled
		{
			get
			{
				return this.Get().enabled;
			}
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00078086 File Offset: 0x00076286
		public static implicit operator InputActionMap(MenuControls.MenuMapActions set)
		{
			return set.Get();
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00078090 File Offset: 0x00076290
		public void AddCallbacks(MenuControls.IMenuMapActions instance)
		{
			if (instance == null || this.m_Wrapper.m_MenuMapActionsCallbackInterfaces.Contains(instance))
			{
				return;
			}
			this.m_Wrapper.m_MenuMapActionsCallbackInterfaces.Add(instance);
			this.Move4.started += instance.OnMove4;
			this.Move4.performed += instance.OnMove4;
			this.Move4.canceled += instance.OnMove4;
			this.Move3.started += instance.OnMove3;
			this.Move3.performed += instance.OnMove3;
			this.Move3.canceled += instance.OnMove3;
			this.Move2.started += instance.OnMove2;
			this.Move2.performed += instance.OnMove2;
			this.Move2.canceled += instance.OnMove2;
			this.Move1.started += instance.OnMove1;
			this.Move1.performed += instance.OnMove1;
			this.Move1.canceled += instance.OnMove1;
			this.Move0.started += instance.OnMove0;
			this.Move0.performed += instance.OnMove0;
			this.Move0.canceled += instance.OnMove0;
			this.Accept.started += instance.OnAccept;
			this.Accept.performed += instance.OnAccept;
			this.Accept.canceled += instance.OnAccept;
			this.Back.started += instance.OnBack;
			this.Back.performed += instance.OnBack;
			this.Back.canceled += instance.OnBack;
			this.BackDown.started += instance.OnBackDown;
			this.BackDown.performed += instance.OnBackDown;
			this.BackDown.canceled += instance.OnBackDown;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00078308 File Offset: 0x00076508
		private void UnregisterCallbacks(MenuControls.IMenuMapActions instance)
		{
			this.Move4.started -= instance.OnMove4;
			this.Move4.performed -= instance.OnMove4;
			this.Move4.canceled -= instance.OnMove4;
			this.Move3.started -= instance.OnMove3;
			this.Move3.performed -= instance.OnMove3;
			this.Move3.canceled -= instance.OnMove3;
			this.Move2.started -= instance.OnMove2;
			this.Move2.performed -= instance.OnMove2;
			this.Move2.canceled -= instance.OnMove2;
			this.Move1.started -= instance.OnMove1;
			this.Move1.performed -= instance.OnMove1;
			this.Move1.canceled -= instance.OnMove1;
			this.Move0.started -= instance.OnMove0;
			this.Move0.performed -= instance.OnMove0;
			this.Move0.canceled -= instance.OnMove0;
			this.Accept.started -= instance.OnAccept;
			this.Accept.performed -= instance.OnAccept;
			this.Accept.canceled -= instance.OnAccept;
			this.Back.started -= instance.OnBack;
			this.Back.performed -= instance.OnBack;
			this.Back.canceled -= instance.OnBack;
			this.BackDown.started -= instance.OnBackDown;
			this.BackDown.performed -= instance.OnBackDown;
			this.BackDown.canceled -= instance.OnBackDown;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00078555 File Offset: 0x00076755
		public void RemoveCallbacks(MenuControls.IMenuMapActions instance)
		{
			if (this.m_Wrapper.m_MenuMapActionsCallbackInterfaces.Remove(instance))
			{
				this.UnregisterCallbacks(instance);
			}
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00078574 File Offset: 0x00076774
		public void SetCallbacks(MenuControls.IMenuMapActions instance)
		{
			foreach (MenuControls.IMenuMapActions instance2 in this.m_Wrapper.m_MenuMapActionsCallbackInterfaces)
			{
				this.UnregisterCallbacks(instance2);
			}
			this.m_Wrapper.m_MenuMapActionsCallbackInterfaces.Clear();
			this.AddCallbacks(instance);
		}

		// Token: 0x04000F78 RID: 3960
		private MenuControls m_Wrapper;
	}

	// Token: 0x0200017C RID: 380
	public interface IMenuMapActions
	{
		// Token: 0x06000D0E RID: 3342
		void OnMove4(InputAction.CallbackContext context);

		// Token: 0x06000D0F RID: 3343
		void OnMove3(InputAction.CallbackContext context);

		// Token: 0x06000D10 RID: 3344
		void OnMove2(InputAction.CallbackContext context);

		// Token: 0x06000D11 RID: 3345
		void OnMove1(InputAction.CallbackContext context);

		// Token: 0x06000D12 RID: 3346
		void OnMove0(InputAction.CallbackContext context);

		// Token: 0x06000D13 RID: 3347
		void OnAccept(InputAction.CallbackContext context);

		// Token: 0x06000D14 RID: 3348
		void OnBack(InputAction.CallbackContext context);

		// Token: 0x06000D15 RID: 3349
		void OnBackDown(InputAction.CallbackContext context);
	}
}
