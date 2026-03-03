<template>
  <div class="purchase-statistics-container">
    <h2>采购统计分析</h2>
    <el-card class="mb-4">
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="统计周期">
          <el-select v-model="searchForm.period" placeholder="请选择统计周期">
            <el-option label="月度" value="month"></el-option>
            <el-option label="季度" value="quarter"></el-option>
            <el-option label="年度" value="year"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="年份">
          <el-input-number v-model="searchForm.year" :min="2020" :max="2030" style="width: 120px"></el-input-number>
        </el-form-item>
        <el-form-item label="月份">
          <el-select v-model="searchForm.month" placeholder="请选择月份">
            <el-option v-for="i in 12" :key="i" :label="i + '月'" :value="i"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>
    
    <div class="grid-container">
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>采购总额</span>
          </div>
        </template>
        <div class="total-purchase">¥{{ totalPurchaseAmount }}</div>
        <div class="change-rate" :class="{ 'positive': purchaseChangeRate > 0, 'negative': purchaseChangeRate < 0 }">
          {{ purchaseChangeRate > 0 ? '+' : '' }}{{ purchaseChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>采购订单数</span>
          </div>
        </template>
        <div class="total-orders">{{ totalPurchaseOrders }}单</div>
        <div class="change-rate" :class="{ 'positive': ordersChangeRate > 0, 'negative': ordersChangeRate < 0 }">
          {{ ordersChangeRate > 0 ? '+' : '' }}{{ ordersChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>平均订单金额</span>
          </div>
        </template>
        <div class="avg-order">¥{{ averageOrderAmount }}</div>
        <div class="change-rate" :class="{ 'positive': avgOrderChange > 0, 'negative': avgOrderChange < 0 }">
          {{ avgOrderChange > 0 ? '+' : '' }}{{ avgOrderChange }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>供应商数量</span>
          </div>
        </template>
        <div class="total-suppliers">{{ totalSuppliers }}家</div>
        <div class="change-rate" :class="{ 'positive': suppliersChange > 0, 'negative': suppliersChange < 0 }">
          {{ suppliersChange > 0 ? '+' : '' }}{{ suppliersChange }}% 较上期
        </div>
      </el-card>
    </div>
    
    <el-card class="mb-4">
      <template #header>
        <div class="card-header">
          <span>采购趋势</span>
        </div>
      </template>
      <div id="purchaseTrendChart" class="chart-container"></div>
    </el-card>
    
    <el-card>
      <template #header>
        <div class="card-header">
          <span>供应商采购占比</span>
        </div>
      </template>
      <div id="supplierPurchaseChart" class="chart-container"></div>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, watch } from 'vue'
import * as echarts from 'echarts'

const searchForm = reactive({
  period: 'month',
  year: 2024,
  month: 1
})

// 模拟数据
const totalPurchaseAmount = ref(150000)
const purchaseChangeRate = ref(12.5)
const totalPurchaseOrders = ref(25)
const ordersChangeRate = ref(8.3)
const averageOrderAmount = ref(6000)
const avgOrderChange = ref(3.8)
const totalSuppliers = ref(12)
const suppliersChange = ref(0)

let purchaseTrendChart = null
let supplierPurchaseChart = null

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
  // 这里可以根据搜索条件更新图表数据
}

const resetForm = () => {
  searchForm.period = 'month'
  searchForm.year = 2024
  searchForm.month = 1
}

const initCharts = () => {
  // 初始化采购趋势图表
  const trendChartDom = document.getElementById('purchaseTrendChart')
  if (trendChartDom) {
    purchaseTrendChart = echarts.init(trendChartDom)
    const trendOption = {
      tooltip: {
        trigger: 'axis'
      },
      legend: {
        data: ['采购金额', '订单数量']
      },
      xAxis: {
        type: 'category',
        data: ['1月', '2月', '3月', '4月', '5月', '6月', '7月', '8月', '9月', '10月', '11月', '12月']
      },
      yAxis: [
        {
          type: 'value',
          name: '采购金额',
          axisLabel: {
            formatter: '¥{value}'
          }
        },
        {
          type: 'value',
          name: '订单数量',
          axisLabel: {
            formatter: '{value}单'
          }
        }
      ],
      series: [
        {
          name: '采购金额',
          type: 'line',
          data: [120000, 130000, 140000, 150000, 160000, 150000, 170000, 160000, 180000, 190000, 200000, 210000]
        },
        {
          name: '订单数量',
          type: 'line',
          yAxisIndex: 1,
          data: [20, 22, 23, 25, 26, 24, 27, 26, 28, 29, 30, 31]
        }
      ]
    }
    purchaseTrendChart.setOption(trendOption)
  }

  // 初始化供应商采购占比图表
  const supplierChartDom = document.getElementById('supplierPurchaseChart')
  if (supplierChartDom) {
    supplierPurchaseChart = echarts.init(supplierChartDom)
    const supplierOption = {
      tooltip: {
        trigger: 'item',
        formatter: '{b}: {c} ({d}%)'
      },
      legend: {
        orient: 'vertical',
        left: 'left',
        data: ['上海医疗器械有限公司', '北京医疗用品公司', '广州医疗设备有限公司', '深圳医疗科技公司', '其他']
      },
      series: [
        {
          name: '供应商采购占比',
          type: 'pie',
          radius: '60%',
          center: ['50%', '50%'],
          data: [
            { value: 50000, name: '上海医疗器械有限公司' },
            { value: 35000, name: '北京医疗用品公司' },
            { value: 30000, name: '广州医疗设备有限公司' },
            { value: 25000, name: '深圳医疗科技公司' },
            { value: 10000, name: '其他' }
          ],
          emphasis: {
            itemStyle: {
              shadowBlur: 10,
              shadowOffsetX: 0,
              shadowColor: 'rgba(0, 0, 0, 0.5)'
            }
          }
        }
      ]
    }
    supplierPurchaseChart.setOption(supplierOption)
  }
}

const handleResize = () => {
  if (purchaseTrendChart) {
    purchaseTrendChart.resize()
  }
  if (supplierPurchaseChart) {
    supplierPurchaseChart.resize()
  }
}

onMounted(() => {
  initCharts()
  window.addEventListener('resize', handleResize)
})

watch(() => [searchForm.period, searchForm.year, searchForm.month], () => {
  // 当搜索条件变化时，可以重新加载图表数据
  handleSearch()
})
</script>

<style scoped>
.purchase-statistics-container {
  padding: 20px;
}

.grid-container {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
  margin-bottom: 20px;
}

.grid-item {
  min-height: 150px;
  height: auto;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.total-purchase, .total-orders, .avg-order, .total-suppliers {
  font-size: 24px;
  font-weight: bold;
  margin: 10px 0;
}

.change-rate {
  font-size: 14px;
}

.change-rate.positive {
  color: #67C23A;
}

.change-rate.negative {
  color: #F56C6C;
}

.chart-container {
  width: 100%;
  height: 400px;
}
</style>