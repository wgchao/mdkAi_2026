<template>
  <div class="stock-statistics-container">
    <h2>出入库统计分析</h2>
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
            <span>入库总量</span>
          </div>
        </template>
        <div class="total-in">¥{{ totalStockInAmount }}</div>
        <div class="change-rate" :class="{ 'positive': stockInChangeRate > 0, 'negative': stockInChangeRate < 0 }">
          {{ stockInChangeRate > 0 ? '+' : '' }}{{ stockInChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>出库总量</span>
          </div>
        </template>
        <div class="total-out">¥{{ totalStockOutAmount }}</div>
        <div class="change-rate" :class="{ 'positive': stockOutChangeRate > 0, 'negative': stockOutChangeRate < 0 }">
          {{ stockOutChangeRate > 0 ? '+' : '' }}{{ stockOutChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>净入库量</span>
          </div>
        </template>
        <div class="net-in" :class="{ 'positive': netStockIn > 0, 'negative': netStockIn < 0 }">
          {{ netStockIn > 0 ? '+' : '' }}¥{{ netStockIn }}
        </div>
        <div class="change-rate" :class="{ 'positive': netStockChange > 0, 'negative': netStockChange < 0 }">
          {{ netStockChange > 0 ? '+' : '' }}{{ netStockChange }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>出入库笔数</span>
          </div>
        </template>
        <div class="total-transactions">{{ totalTransactions }}笔</div>
        <div class="change-rate" :class="{ 'positive': transactionsChange > 0, 'negative': transactionsChange < 0 }">
          {{ transactionsChange > 0 ? '+' : '' }}{{ transactionsChange }}% 较上期
        </div>
      </el-card>
    </div>
    
    <el-card class="mb-4">
      <template #header>
        <div class="card-header">
          <span>出入库趋势</span>
        </div>
      </template>
      <div id="stockTrendChart" class="chart-container"></div>
    </el-card>
    
    <el-card>
      <template #header>
        <div class="card-header">
          <span>出入库分类统计</span>
        </div>
      </template>
      <div id="stockCategoryChart" class="chart-container"></div>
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
const totalStockInAmount = ref(250000)
const stockInChangeRate = ref(8.5)
const totalStockOutAmount = ref(220000)
const stockOutChangeRate = ref(5.2)
const netStockIn = ref(30000)
const netStockChange = ref(15.3)
const totalTransactions = ref(120)
const transactionsChange = ref(3.5)

let stockTrendChart = null
let stockCategoryChart = null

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
  // 初始化出入库趋势图表
  const trendChartDom = document.getElementById('stockTrendChart')
  if (trendChartDom) {
    stockTrendChart = echarts.init(trendChartDom)
    const trendOption = {
      tooltip: {
        trigger: 'axis'
      },
      legend: {
        data: ['入库', '出库']
      },
      xAxis: {
        type: 'category',
        data: ['1月', '2月', '3月', '4月', '5月', '6月', '7月', '8月', '9月', '10月', '11月', '12月']
      },
      yAxis: {
        type: 'value',
        axisLabel: {
          formatter: '¥{value}'
        }
      },
      series: [
        {
          name: '入库',
          type: 'bar',
          data: [220000, 230000, 250000, 240000, 260000, 250000, 270000, 260000, 280000, 290000, 300000, 310000]
        },
        {
          name: '出库',
          type: 'bar',
          data: [200000, 210000, 220000, 215000, 230000, 220000, 240000, 235000, 250000, 260000, 270000, 280000]
        }
      ]
    }
    stockTrendChart.setOption(trendOption)
  }

  // 初始化出入库分类统计图表
  const categoryChartDom = document.getElementById('stockCategoryChart')
  if (categoryChartDom) {
    stockCategoryChart = echarts.init(categoryChartDom)
    const categoryOption = {
      tooltip: {
        trigger: 'item',
        formatter: '{b}: {c} ({d}%)'
      },
      legend: {
        orient: 'vertical',
        left: 'left',
        data: ['活检器械', '注射器械', '内镜配件', '消毒用品', '其他']
      },
      series: [
        {
          name: '入库分类',
          type: 'pie',
          radius: '40%',
          center: ['25%', '50%'],
          data: [
            { value: 100000, name: '活检器械' },
            { value: 60000, name: '注射器械' },
            { value: 50000, name: '内镜配件' },
            { value: 30000, name: '消毒用品' },
            { value: 10000, name: '其他' }
          ],
          emphasis: {
            itemStyle: {
              shadowBlur: 10,
              shadowOffsetX: 0,
              shadowColor: 'rgba(0, 0, 0, 0.5)'
            }
          }
        },
        {
          name: '出库分类',
          type: 'pie',
          radius: '40%',
          center: ['75%', '50%'],
          data: [
            { value: 90000, name: '活检器械' },
            { value: 55000, name: '注射器械' },
            { value: 45000, name: '内镜配件' },
            { value: 25000, name: '消毒用品' },
            { value: 5000, name: '其他' }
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
    stockCategoryChart.setOption(categoryOption)
  }
}

const handleResize = () => {
  if (stockTrendChart) {
    stockTrendChart.resize()
  }
  if (stockCategoryChart) {
    stockCategoryChart.resize()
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
.stock-statistics-container {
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

.total-in, .total-out, .net-in, .total-transactions {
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

.net-in.positive {
  color: #67C23A;
}

.net-in.negative {
  color: #F56C6C;
}

.chart-container {
  width: 100%;
  height: 400px;
}
</style>