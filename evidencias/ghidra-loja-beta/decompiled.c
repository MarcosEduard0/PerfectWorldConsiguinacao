
/* FUNCTION 1405f8240 FUN_1405f8240 */

undefined8 FUN_1405f8240(undefined8 param_1,ulonglong param_2)

{
  func_0x0001405f7ef0();
  if ((param_2 & 1) != 0) {
    func_0x0001412b8a2c(param_1,0x760);
  }
  return param_1;
}



/* FUNCTION 1405f9030 FUN_1405f9030 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1405f9030(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  int iVar5;
  longlong *plVar6;
  undefined8 uStackX_8;
  
  if (*(longlong *)(param_1 + 0x3c0) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x141410de8);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b599c0,0);
    *(undefined8 *)(param_1 + 0x3c0) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x3c8) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x1414a2fa8);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b59a48,0);
    *(undefined8 *)(param_1 + 0x3c8) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x488) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x14143ce10);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597a0,0);
    *(undefined8 *)(param_1 + 0x488) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x480) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x14143ce20);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597a0,0);
    *(undefined8 *)(param_1 + 0x480) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x490) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x141435028);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597a0,0);
    *(undefined8 *)(param_1 + 0x490) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x498) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x141411528);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597d0,0);
    *(undefined8 *)(param_1 + 0x498) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x720) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x141426570);
    *(undefined8 *)(param_1 + 0x720) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x728) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x14149ffb8);
    *(undefined8 *)(param_1 + 0x728) = uVar2;
  }
  if (*(longlong *)(param_1 + 0x730) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x1414a2fe8);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b59b88,0);
    *(undefined8 *)(param_1 + 0x730) = uVar2;
  }
  iVar5 = 1;
  plVar6 = (longlong *)(param_1 + 0x540);
  lVar4 = 0x14;
  do {
    uStackX_8 = _DAT_141ae72a0;
    func_0x000140f75920(&uStackX_8,0x14143fb90,iVar5);
    if (plVar6[-0x14] == 0) {
      uVar2 = func_0x00014115bd20(param_1,uStackX_8);
      lVar3 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597d0,0);
      plVar6[-0x14] = lVar3;
    }
    func_0x000140f75920(&uStackX_8,0x141415e14,iVar5);
    if (*plVar6 == 0) {
      uVar2 = func_0x00014115bd20(param_1,uStackX_8);
      lVar3 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597a0,0);
      *plVar6 = lVar3;
    }
    func_0x000140f75920(&uStackX_8,0x1414a3000,iVar5);
    if (plVar6[0x14] == 0) {
      uVar2 = func_0x00014115bd20(param_1,uStackX_8);
      lVar3 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597d0,0);
      plVar6[0x14] = lVar3;
    }
    func_0x000140f75920(&uStackX_8,0x14140a3d0,iVar5);
    if (plVar6[0x28] == 0) {
      uVar2 = func_0x00014115bd20(param_1,uStackX_8);
      lVar3 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b596f0,0);
      plVar6[0x28] = lVar3;
    }
    func_0x000140f74f30(&uStackX_8);
    iVar5 = iVar5 + 1;
    plVar6 = plVar6 + 1;
    lVar4 = lVar4 + -1;
  } while (lVar4 != 0);
  if (*(longlong *)(param_1 + 0x3d0) == 0) {
    uVar2 = func_0x00014115bd20(param_1,0x1414a3010);
    uVar2 = func_0x0001412bd054(uVar2,0,0x141b596b0,0x141b597d0,0);
    *(undefined8 *)(param_1 + 0x3d0) = uVar2;
  }
  *(undefined4 *)(param_1 + 0x748) = 0xffffffff;
  puVar1 = *(undefined8 **)(param_1 + 0x738);
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
  puVar1 = *(undefined8 **)(param_1 + 0x740);
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
  uVar2 = func_0x0001405f85e0(1,param_1);
  *(undefined8 *)(param_1 + 0x738) = uVar2;
  uVar2 = func_0x0001405f85e0(0,param_1);
  *(undefined8 *)(param_1 + 0x740) = uVar2;
  func_0x0001405f86c0(param_1);
  *(undefined8 *)(param_1 + 0x458) = *(undefined8 *)(param_1 + 0x3c0);
  return CONCAT71((int7)((ulonglong)*(undefined8 *)(param_1 + 0x3c0) >> 8),1);
}



/* FUNCTION 1405f9630 FUN_1405f9630 */

/* WARNING: Removing unreachable block (ram,0x000140f76730) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1405f9630(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  ulonglong *puVar3;
  undefined2 *puVar4;
  ulonglong uStackX_18;
  undefined8 uStackX_20;
  undefined auStack_468 [32];
  undefined8 uStack_448;
  ulonglong *puStack_440;
  undefined auStack_438 [8];
  undefined8 uStack_430;
  undefined auStack_428 [15];
  undefined2 uStack_419;
  undefined auStack_414 [996];
  undefined8 uStack_30;
  ulonglong uStack_18;
  
  uStack_30 = 0x1405f963e;
  lVar2 = func_0x0001403a2ed0();
  if (*(longlong *)(lVar2 + 13000) == 0) {
    return;
  }
  uStack_30 = 0x1405f9652;
  func_0x0001405f8460(param_1,1);
  uStack_30 = 0x1405f9669;
  (**(code **)(**(longlong **)(param_1 + 0x3d0) + 0x88))
            (*(longlong **)(param_1 + 0x3d0),0x14168be40);
  uStack_30 = 0x1405f9679;
  func_0x000140f780b0(*(longlong *)(param_1 + 0x470) + -0xc);
  *(undefined8 *)(param_1 + 0x470) = _DAT_141ae73b8;
  uStackX_18 = (ulonglong)*(byte *)(param_1 + 0x75c);
  uStack_430 = 0xfffffffffffffffe;
  uStack_18 = _DAT_141b58370 ^ (ulonglong)auStack_468;
  uStackX_20 = param_4;
  func_0x000140f74ec0(auStack_438,0x141611558);
  func_0x000140f7a010(auStack_428,_DAT_141ae73e8,auStack_438);
  func_0x000140f74f30();
  lVar2 = 0;
  do {
    cVar1 = *(char *)(lVar2 + 0x141611564);
    *(char *)((longlong)&uStack_419 + lVar2 + 1) = cVar1;
    lVar2 = lVar2 + 1;
  } while (cVar1 != '\0');
  puVar3 = (ulonglong *)func_0x0001400cf500();
  uStack_448 = 0;
  puStack_440 = &uStackX_18;
  __stdio_common_vsprintf(*puVar3 | 1,auStack_414,0x3fc,0x1414a3020);
  puVar4 = &uStack_419;
  do {
    puVar4 = (undefined2 *)((longlong)puVar4 + 1);
  } while (*(char *)puVar4 != '\0');
  *puVar4 = _DAT_141687ea0;
  func_0x000140f76640((longlong)&uStack_419 + 1);
  func_0x000140f7a470(auStack_428);
  func_0x0001412b8c40(uStack_18 ^ (ulonglong)auStack_468);
  return;
}



/* FUNCTION 1405f96b0 FUN_1405f96b0 */

void FUN_1405f96b0(longlong param_1)

{
  char cVar1;
  undefined4 uVar2;
  uint uVar3;
  longlong *plVar4;
  longlong lVar5;
  
  func_0x0001405fc740();
  if ((-1 < *(int *)(param_1 + 0x748)) &&
     (plVar4 = *(longlong **)(param_1 + 0x738 + (longlong)*(int *)(param_1 + 0x748) * 8),
     plVar4 != (longlong *)0x0)) {
    (**(code **)(*plVar4 + 0x28))();
  }
  func_0x0001405f9d50(param_1);
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414a3078);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414a3088);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414a3098);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414a30a8);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414a2f90);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414a2fa0);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x14140de90);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x141417548);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414407d8);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  plVar4 = (longlong *)func_0x00014115bd20(param_1,0x1414a30b8);
  (**(code **)(*plVar4 + 0x70))(plVar4,*(char *)(*(longlong *)(param_1 + 0x3c0) + 0xa8) == '\0');
  cVar1 = *(char *)(*(longlong *)(param_1 + 0x738 + (longlong)*(int *)(param_1 + 0x748) * 8) + 0x10)
  ;
  plVar4 = *(longlong **)(param_1 + 0x720);
  if (*(char *)(plVar4 + 0x15) != cVar1) {
    (**(code **)(*plVar4 + 0x70))(plVar4,cVar1);
  }
  plVar4 = *(longlong **)(param_1 + 0x728);
  if (*(char *)(plVar4 + 0x15) == cVar1) {
    (**(code **)(*plVar4 + 0x70))(plVar4,cVar1 == '\0');
  }
  uVar2 = GetTickCount();
  if (*(char *)(param_1 + 0x74c) != '\0') {
    uVar3 = func_0x000140d56c80(uVar2,*(undefined4 *)(param_1 + 0x750));
    if (499 < uVar3) {
      lVar5 = func_0x000140b55a90();
      func_0x000140c037e0(*(undefined8 *)(lVar5 + 13000),*(undefined *)(param_1 + 0x754),
                          *(undefined4 *)(param_1 + 0x758));
      *(undefined *)(param_1 + 0x74c) = 0;
    }
  }
  return;
}


