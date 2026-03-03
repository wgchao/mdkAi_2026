<template>
  <div class="inventory-statistics-container">
    <h2>库存统计分析</h2>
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
            <span>库存总值</span>
          </div>
        </template>
        <div class="total-amount">¥{{ totalInventoryAmount }}</div>
        <div class="change-rate" :class="{ 'positive': inventoryChangeRate > 0, 'negative': inventoryChangeRate < 0 }">
          {{ inventoryChangeRate > 0 ? '+' : '' }}{{ inventoryChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>库存周转率</span>
          </div>
        </template>
        <div class="turnover-rate">{{ inventoryTurnoverRate }}次</div>
        <div class="change-rate" :class="{ 'positive': turnoverChangeRate > 0, 'negative': turnoverChangeRate < 0 }">
          {{ turnoverChangeRate > 0 ? '+' : '' }}{{ turnoverChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>库存预警数</span>
          </div>
        </template>
        <div class="warning-count">{{ inventoryWarningCount }}项</div>
        <div class="change-rate" :class="{ 'positive': warningChangeRate < 0, 'negative': warningChangeRate > 0 }">
          {{ warningChangeRate > 0 ? '+' : '' }}{{ warningChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>库存品种数</span>
          </div>
        </template>
        <div class="category-count">{{ inventoryCategoryCount }}种</div>
        <div class="change-rate" :class="{ 'positive': categoryChangeRate > 0, 'negative': categoryChangeRate < 0 }">
          {{ categoryChangeRate > 0 ? '+' : '' }}{{ categoryChangeRate }}% 较上期
        </div>
      </el-card>
    </div>
    
    <el-card class="mb-4">
      <template #header>
        <div class="card-header">
          <span>库存分类占比</span>
        </div>
      </template>
      <div id="inventoryCategoryChart" class="chart-container"></div>
    </el-card>
    
    <el-card>
      <template #header>
        <div class="card-header">
          <span>库存趋势分析</span>
        </div>
      </template>
      <div id="inventoryTrendChart" class="chart-container"></div>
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
const totalInventoryAmount = ref(1250000)
const inventoryChangeRate = ref(5.2)
const inventoryTurnoverRate = ref(8.5)
const turnoverChangeRate = ref(-1.2)
const inventoryWarningCount = ref(15)
const warningChangeRate = ref(-20)
const inventoryCategoryCount = ref(280)
const categoryChangeRate = ref(8)

let inventoryCategoryChart = null
let inventoryTrendChart = null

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
  // 初始化库存分类占比图表
  const categoryChartDom = document.getElementById('inventoryCategoryChart')
  if (categoryChartDom) {
    inventoryCategoryChart = echarts.init(categoryChartDom)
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
          name: '库存分类',
          type: 'pie',
          radius: '60%',
          center: ['50%', '50%'],
          data: [
            { value: 450000, name: '活检器械' },
            { value: 300000, name: '注射器械' },
            { value: 250000, name: '内镜配件' },
            { value: 150000, name: '消毒用品' },
            { value: 100000, name: '其他' }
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
    inventoryCategoryChart.setOption(categoryOption)
  }

  // 初始化库存趋势分析图表
  const trendChartDom = document.getElementById('inventoryTrendChart')
  if (trendChartDom) {
    inventoryTrendChart = echarts.init(trendChartDom)
    const trendOption = {
      tooltip: {
        trigger: 'axis'
      },
      legend: {
        data: ['库存总值', '库存数量']
      },
      xAxis: {
        type: 'category',
        data: ['1月', '2月', '3月', '4月', '5月', '6月', '7月', '8月', '9月', '10月', '11月', '12月']
      },
      yAxis: [
        {
          type: 'value',
          name: '库存总值',
          axisLabel: {
            formatter: '¥{value}'
          }
        },
        {
          type: 'value',
          name: '库存数量',
          axisLabel: {
            formatter: '{value}件'
          }
        }
      ],
      series: [
        {
          name: '库存总值',
          type: 'line',
          data: [1100000, 1150000, 1200000, 1180000, 1220000, 1250000, 1300000, 1280000, 1320000, 1350000, 1380000, 1400000]
        },
        {
          name: '库存数量',
          type: 'line',
          yAxisIndex: 1,
          data: [8500, 8800, 9000, 8900, 9100, 9200, 9400, 9300, 9500, 9600, 9700, 9800]
        }
      ]
    }
    inventoryTrendChart.setOption(trendOption)
  }
}

const handleResize = () => {
  if (inventoryCategoryChart) {
    inventoryCategoryChart.resize()
  }
  if (inventoryTrendChart) {
    inventoryTrendChart.resize()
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
.inventory-statistics-container {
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

.total-amount, .turnover-rate, .warning-count, .category-count {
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