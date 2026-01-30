# 天机阁 / TIANJI - 智能包裹分配系统

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-9.0-blue)
![React](https://img.shields.io/badge/React-19-blue)

基于领域驱动设计(DDD)和事件驱动架构(EDA)的智能包裹分配解决方案，采用动态规划算法实现最小包裹数优化。

## 🏗️ 系统架构

### 技术栈

**后端**
- ASP.NET Core 9.0
- MediatR (CQRS模式)
- xUnit + FluentAssertions (测试)
- 领域驱动设计 (DDD) 分层架构

**前端**
- React 19 + TypeScript
- Vite (构建工具)
- Tailwind CSS (样式)
- React Query (状态管理)
- TanStack Query Devtools

### 架构设计

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│    API      │───▶│ Application │───▶│  Domain     │───▶│Infrastructure│
│ Controllers │    │   Layer     │    │   Layer     │    │   Layer     │
└─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘
       ▲                    ▲                   ▲                   ▲
       │                    │                   │                   │
       ▼                    ▼                   ▼                   ▼
┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│   Swagger   │    │  MediatR    │    │ Value Obj.  │    │ Event       │
│ Documentation│    │ CQRS        │    │ Entities    │    │ Handlers    │
└─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘
```

## 🔧 核心功能

### 🎯 动态规划算法
采用经典动态规划思想解决"最小包裹数"问题：
- 状态转移方程：`dp[i] = min(dp[i - packSize] + 1)`
- 时间复杂度：O(n × m)，其中n为目标数量，m为包装规格数
- 空间复杂度：O(n)

### 📦 领域模型设计

**核心实体**
- `Order`: 订单聚合根
- `ProductCode`: 产品代码值对象
- `Money`: 金额值对象
- `PackageOption`: 包装选项值对象

**领域服务**
- `IPackagingStrategy`: 包装策略服务接口
- `PackagingService`: 动态规划算法实现

### ⚡ 事件驱动架构
- `CreateOrderCommand`: 创建订单命令
- `OrderCreatedEvent`: 订单创建事件
- `EmailNotificationHandler`: 邮件通知处理器
- `InventoryUpdateHandler`: 库存更新处理器

## 🚀 快速开始

### 环境要求
- .NET 9.0 SDK
- Node.js 18+
- Visual Studio 2022 或 VS Code

### 后端启动

```bash
# 进入后端目录
cd backend

# 运行单元测试
dotnet test

# 启动API服务
dotnet run --project API/Bgl.Api.csproj
```

API将在 `http://localhost:5110` 启动，Swagger文档地址：`http://localhost:5110/swagger`

### 前端启动

```bash
# 进入前端目录
cd frontend

# 安装依赖
npm install

# 启动开发服务器
npm run dev
```

前端将在 `http://localhost:5173` 启动

## 🧪 API接口

### 获取产品信息
```http
GET /api/products
```

**响应示例:**
```json
[
  {
    "code": "CE",
    "name": "洗发水",
    "packages": [
      {"size": 3, "price": 15.00},
      {"size": 5, "price": 20.00},
      {"size": 9, "price": 30.00}
    ]
  }
]
```

### 创建订单
```http
POST /api/orders
Content-Type: application/json

{
  "items": [
    {
      "productCode": "CE",
      "quantity": 10,
      "unitPrice": 20.0
    }
  ]
}
```

**响应示例:**
```json
{
  "orderId": "550e8400-e29b-41d4-a716-446655440000",
  "packageAllocations": [
    {
      "productCode": "CE",
      "packageSize": 5,
      "count": 2,
      "packagePrice": 20.00
    }
  ],
  "totalAmount": 40.00,
  "message": "订单创建成功"
}
```

## 📊 算法演示

### 示例1：10件洗发水
- 可选包装：3件装(¥15)、5件装(¥20)、9件装(¥30)
- 最优解：2个5件装 = 10件，总费用¥40

### 示例2：14件护发素  
- 可选包装：3件装(¥12)、5件装(¥18)、9件装(¥27)
- 最优解：1个9件装 + 1个5件装 = 14件，总费用¥45

## 🧪 测试覆盖

项目包含完整的单元测试套件：

```bash
# 运行所有测试
dotnet test

# 查看测试覆盖率
dotnet test --collect:"XPlat Code Coverage"
```

**测试用例包括:**
- ✅ 基本包装分配场景
- ✅ 边界条件处理
- ✅ 异常情况处理
- ✅ 算法正确性验证
- ✅ 性能边界测试

## 📁 项目结构

```
GroceryShop/
├── backend/
│   ├── API/              # Web API层
│   │   ├── Controllers/  # API控制器
│   │   └── Program.cs    # 启动配置
│   ├── Application/      # 应用层
│   │   ├── Commands/     # 命令定义
│   │   ├── Events/       # 事件定义
│   │   ├── Handlers/     # 命令/事件处理器
│   │   └── Services/     # 应用服务
│   ├── Domain/           # 领域层
│   │   ├── Entities/     # 领域实体
│   │   └── Services/     # 领域服务
│   ├── Infrastructure/   # 基础设施层
│   │   ├── Extensions/   # 扩展方法
│   │   └── Handlers/     # 基础设施处理器
│   └── Tests/            # 单元测试
└── frontend/
    ├── src/
    │   ├── components/   # React组件
    │   ├── hooks/        # 自定义Hooks
    │   ├── services/     # API服务
    │   └── App.tsx       # 主应用组件
    └── package.json      # 前端依赖配置
```

## 🤝 开发规范

### 代码质量
- 遵循Clean Code原则
- 使用TDD开发模式
- 完整的单元测试覆盖
- 详细的代码注释

### Git提交规范
```bash
feat: 新功能
fix: 修复bug
docs: 文档更新
style: 代码格式调整
refactor: 代码重构
test: 测试相关
chore: 构建过程或辅助工具变动
```

## 👥 团队贡献

**项目作者:** Arik Hobbs  
**项目名称:** 天机阁 / TIANJI  
**许可证:** MIT License

## 📞 支持

如有问题或建议，请提交Issue或Pull Request。

---
*让每一次包装都成为最优解 📦✨*