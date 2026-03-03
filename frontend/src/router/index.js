import { createRouter, createWebHistory } from 'vue-router'
import Login from '../views/Login.vue'
import Home from '../views/Home.vue'

// 基础信息管理模块
const BasicInfoRoutes = [
  {
    path: 'consumable-category',
    name: 'ConsumableCategory',
    component: () => import('../views/basic-info/ConsumableCategory.vue'),
    meta: { title: '耗材分类维护' }
  },
  {
    path: 'consumable-info',
    name: 'ConsumableInfo',
    component: () => import('../views/basic-info/ConsumableInfo.vue'),
    meta: { title: '耗材信息管理' }
  },
  {
    path: 'supplier',
    name: 'Supplier',
    component: () => import('../views/basic-info/Supplier.vue'),
    meta: { title: '供应商管理' }
  },
  {
    path: 'device',
    name: 'Device',
    component: () => import('../views/basic-info/Device.vue'),
    meta: { title: '内镜设备管理' }
  }
]

// 库存管理模块
const InventoryRoutes = [
  {
    path: 'stock-in',
    name: 'StockIn',
    component: () => import('../views/inventory/StockIn.vue'),
    meta: { title: '入库管理' }
  },
  {
    path: 'stock-out',
    name: 'StockOut',
    component: () => import('../views/inventory/StockOut.vue'),
    meta: { title: '出库管理' }
  },
  {
    path: 'stock-monitor',
    name: 'StockMonitor',
    component: () => import('../views/inventory/StockMonitor.vue'),
    meta: { title: '库存监控' }
  }
]

// 库存盘点模块
const InventoryCheckRoutes = [
  {
    path: 'check-plan',
    name: 'CheckPlan',
    component: () => import('../views/inventory-check/CheckPlan.vue'),
    meta: { title: '盘点计划管理' }
  },
  {
    path: 'check-record',
    name: 'CheckRecord',
    component: () => import('../views/inventory-check/CheckRecord.vue'),
    meta: { title: '盘点记录管理' }
  }
]

// 采购管理模块
const PurchaseRoutes = [
  {
    path: 'purchase-plan',
    name: 'PurchasePlan',
    component: () => import('../views/purchase/PurchasePlan.vue'),
    meta: { title: '采购计划管理' }
  },
  {
    path: 'purchase-execution',
    name: 'PurchaseExecution',
    component: () => import('../views/purchase/PurchaseExecution.vue'),
    meta: { title: '采购执行管理' }
  }
]

// 统计分析模块
const StatisticsRoutes = [
  {
    path: 'inventory-statistics',
    name: 'InventoryStatistics',
    component: () => import('../views/statistics/InventoryStatistics.vue'),
    meta: { title: '库存统计分析' }
  },
  {
    path: 'stock-statistics',
    name: 'StockStatistics',
    component: () => import('../views/statistics/StockStatistics.vue'),
    meta: { title: '出入库统计分析' }
  },
  {
    path: 'purchase-statistics',
    name: 'PurchaseStatistics',
    component: () => import('../views/statistics/PurchaseStatistics.vue'),
    meta: { title: '采购统计分析' }
  },
  {
    path: 'usage-statistics',
    name: 'UsageStatistics',
    component: () => import('../views/statistics/UsageStatistics.vue'),
    meta: { title: '耗材使用统计分析' }
  }
]

// 系统管理模块
const SystemRoutes = [
  {
    path: 'user',
    name: 'User',
    component: () => import('../views/system/User.vue'),
    meta: { title: '用户管理' }
  },
  {
    path: 'role',
    name: 'Role',
    component: () => import('../views/system/Role.vue'),
    meta: { title: '角色管理' }
  },
  {
    path: 'log',
    name: 'Log',
    component: () => import('../views/system/Log.vue'),
    meta: { title: '系统日志管理' }
  }
]

// 合规管理模块
const ComplianceRoutes = [
  {
    path: 'qualification',
    name: 'Qualification',
    component: () => import('../views/compliance/Qualification.vue'),
    meta: { title: '资质合规管理' }
  },
  {
    path: 'expired-consumable',
    name: 'ExpiredConsumable',
    component: () => import('../views/compliance/ExpiredConsumable.vue'),
    meta: { title: '过期耗材管理' }
  }
]

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: Login,
    meta: { title: '登录' }
  },
  {
    path: '/',
    name: 'Home',
    component: Home,
    children: [
      // 基础信息管理
      {
        path: 'basic-info',
        name: 'BasicInfo',
        meta: { title: '基础信息管理' },
        children: BasicInfoRoutes
      },
      // 库存管理
      {
        path: 'inventory',
        name: 'Inventory',
        meta: { title: '库存管理' },
        children: InventoryRoutes
      },
      // 库存盘点
      {
        path: 'inventory-check',
        name: 'InventoryCheck',
        meta: { title: '库存盘点' },
        children: InventoryCheckRoutes
      },
      // 采购管理
      {
        path: 'purchase',
        name: 'Purchase',
        meta: { title: '采购管理' },
        children: PurchaseRoutes
      },
      // 合规管理
      {
        path: 'compliance',
        name: 'Compliance',
        meta: { title: '合规管理' },
        children: ComplianceRoutes
      },
      // 统计分析
      {
        path: 'statistics',
        name: 'Statistics',
        meta: { title: '统计分析' },
        children: StatisticsRoutes
      },
      // 系统管理
      {
        path: 'system',
        name: 'System',
        meta: { title: '系统管理' },
        children: SystemRoutes
      }
    ]
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// 路由守卫，设置页面标题
router.beforeEach((to, from, next) => {
  document.title = to.meta.title || '消化内镜耗材管理系统'
  next()
})

export default router