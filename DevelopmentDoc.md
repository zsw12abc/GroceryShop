## 1. 核心领域逻辑 (DDD & TDD)

题目中的核心矛盾在于“最小包裹数”的算法 。在 DDD 中，这属于**领域服务 (Domain Service)**。

### 领域模型设计

* **Aggregate Root**: `Order` (订单聚合根)。
*
**Value Object**: `ProductCode`, `Money`, `PackageOption` 。


*
**Domain Service**: `IPackagingStrategy`。负责执行动态规划算法，确保满足“最小包裹数”约束 。



TDD 实施步骤

1.
**红 (Fail)**：根据题目示例（如 10 CE, 14 HM）编写单元测试 。


2. **绿 (Pass)**：编写 `PackagingService` 逻辑，利用动态规划（DP）实现。
3.
**重构 (Refactor)**：优化算法空间复杂度，确保代码符合 Clean Code 原则 。



---

## 2. 系统架构 (EDA & 后端)

虽然题目业务简单，但引入 EDA 可以展示系统的高度解耦能力。

### 后端架构：ASP.NET Core + MediatR

* **Command**: `CreateOrderCommand`。
* **Event**: `OrderCreatedEvent` (当订单计算完成后触发)。
* **EDA 实现**: 使用 **MediatR** 在进程内实现事件分发。
* 当 `OrderCreatedEvent` 触发时，可以由 `EmailNotificationHandler` 或 `InventoryUpdateHandler` 订阅，模拟真实生产环境中的异步解耦。



### API 设计

*
`GET /api/products`: 获取产品及包装选项 。


*
`POST /api/orders`: 提交订单数量，返回拆解详情 。



---

## 3. 前端实现 (React + Tailwind)

前端应侧重于用户体验和结果的清晰呈现 。

* **状态管理**: 使用 `React Query` 或 `SWR` 处理 API 请求。
* **UI 交互**:
*
**Input**: 用户动态增减产品数量 。


*
**Real-time Breakdown**: 当数量变化时，调用后端接口并以卡片形式展示包裹分配 。




* **样式**: 沿用你熟悉的 **Tailwind CSS**，确保界面整洁且响应式。

---

## 4. 开发档案 (README.md 核心结构)

BGL 特别强调了文档技能 ，建议你的 README 包含以下章节：

### 📜 项目说明

*
**Design Decisions**: 说明为何使用 **动态规划** 解决最小路径问题 。


* **Architecture**: 描述 **DDD** 分层结构（Domain, Application, Infrastructure, API）。
* **EDA**: 解释如何通过 **MediatR** 实现事件驱动，提高系统扩展性。

🛠 运行指南

1.
`cd backend && dotnet test` (优先展示测试 )。


2. `dotnet run` 启动后端 API。
3. `cd frontend && npm install && npm start`。

---

## 5. 关键算法提示 (C#)

在实现 `Part 3` 的逻辑时，动态规划的状态转移方程建议为：
$$dp[i] = \min(dp[i - packSize] + 1)$$

其中 $i$ 为目标件数，$packSize$ 为可选的包装规格 。
