<template>
  <div class="usage-statistics-container">
    <h2>耗材使用统计分析</h2>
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
            <span>使用总量</span>
          </div>
        </template>
        <div class="total-usage">¥{{ totalUsageAmount }}</div>
        <div class="change-rate" :class="{ 'positive': usageChangeRate < 0, 'negative': usageChangeRate > 0 }">
          {{ usageChangeRate > 0 ? '+' : '' }}{{ usageChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>使用数量</span>
          </div>
        </template>
        <div class="total-quantity">{{ totalUsageQuantity }}件</div>
        <div class="change-rate" :class="{ 'positive': quantityChangeRate < 0, 'negative': quantityChangeRate > 0 }">
          {{ quantityChangeRate > 0 ? '+' : '' }}{{ quantityChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>平均使用成本</span>
          </div>
        </template>
        <div class="avg-cost">¥{{ averageUsageCost }}</div>
        <div class="change-rate" :class="{ 'positive': costChangeRate < 0, 'negative': costChangeRate > 0 }">
          {{ costChangeRate > 0 ? '+' : '' }}{{ costChangeRate }}% 较上期
        </div>
      </el-card>
      
      <el-card class="grid-item">
        <template #header>
          <div class="card-header">
            <span>使用科室数</span>
          </div>
        </template>
        <div class="total-departments">{{ totalUsageDepartments }}个</div>
        <div class="change-rate" :class="{ 'positive': deptChangeRate > 0, 'negative': deptChangeRate < 0 }">
          {{ deptChangeRate > 0 ? '+' : '' }}{{ deptChangeRate }}% 较上期
        </div>
      </el-card>
    </div>
    
    <el-card class="mb-4">
      <template #header>
        <div class="card-header">
          <span>使用趋势</span>
        </div>
      </template>
      <div id="usageTrendChart" class="chart-container"></div>
    </el-card>
    
    <el-card>
      <template #header>
        <div class="card-header">
          <span>科室使用分布</span>
        </div>
      </template>
      <div id="departmentUsageChart" class="chart-container"></div>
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
const totalUsageAmount = ref(220000)
const usageChangeRate = ref(3.5)
const totalUsageQuantity = ref(5000)
const quantityChangeRate = ref(2.8)
const averageUsageCost = ref(44)
const costChangeRate = ref(0.7)
const totalUsageDepartments = ref(8)
const deptChangeRate = ref(0)

let usageTrendChart = null
let departmentUsageChart = null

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
  // 初始化使用趋势图表
  const trendChartDom = document.getElementById('usageTrendChart')
  if (trendChartDom) {
    usageTrendChart = echarts.init(trendChartDom)
    const trendOption = {
      tooltip: {
        trigger: 'axis'
      },
      legend: {
        data: ['使用金额', '使用数量']
      },
      xAxis: {
        type: 'category',
        data: ['1月', '2月', '3月', '4月', '5月', '6月', '7月', '8月', '9月', '10月', '11月', '12月']
      },
      yAxis: [
        {
          type: 'value',
          name: '使用金额',
          axisLabel: {
            formatter: '¥{value}'
          }
        },
        {
          type: 'value',
          name: '使用数量',
          axisLabel: {
            formatter: '{value}件'
          }
        }
      ],
      series: [
        {
          name: '使用金额',
          type: 'line',
          data: [200000, 210000, 220000, 215000, 230000, 220000, 240000, 235000, 250000, 260000, 270000, 280000]
        },
        {
          name: '使用数量',
          type: 'line',
          yAxisIndex: 1,
          data: [4500, 4700, 5000, 4900, 5200, 5000, 5400, 5300, 5600, 5800, 6000, 6200]
        }
      ]
    }
    usageTrendChart.setOption(trendOption)
  }

  // 初始化科室使用分布图表
  const deptChartDom = document.getElementById('departmentUsageChart')
  if (deptChartDom) {
    departmentUsageChart = echarts.init(deptChartDom)
    const deptOption = {
      tooltip: {
        trigger: 'item',
        formatter: '{b}: {c} ({d}%)'
      },
      legend: {
        orient: 'vertical',
        left: 'left',
        data: ['消化内科', '内镜中心', '普外科', '胸外科', '麻醉科', 'ICU', '急诊科', '其他']
      },
      series: [
        {
          name: '科室使用分布',
          type: 'pie',
          radius: '60%',
          center: ['50%', '50%'],
          data: [
            { value: 80000, name: '消化内科' },
            { value: 60000, name: '内镜中心' },
            { value: 30000, name: '普外科' },
            { value: 20000, name: '胸外科' },
            { value: 15000, name: '麻醉科' },
            { value: 10000, name: 'ICU' },
            { value: 5000, name: '急诊科' },
            { value: 0, name: '其他' }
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
    departmentUsageChart.setOption(deptOption)
  }
}

const handleResize = () => {
  if (usageTrendChart) {
    usageTrendChart.resize()
  }
  if (departmentUsageChart) {
    departmentUsageChart.resize()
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
.usage-statistics-container {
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

.total-usage, .total-quantity, .avg-cost, .total-departments {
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